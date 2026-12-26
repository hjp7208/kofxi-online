const assert = require('node:assert/strict');

// Each physical slot remembers the inputs executed since that snapshot. During
// correction, trade intermediate saves for at most two extra prefix steps.
module.exports = function replayCheckpoints(core) {
  const slots = [];
  const reuseSettledPair = process.env.KOFXI_TEST_REUSE_SETTLED_2F === '1';
  let restoredFrom = null;
  let replay = false;
  return {
    async save(frame, settled = false) {
      if (replay && frame - slots.at(-1).frame < 3) return;
      if (!replay && restoredFrom !== null) {
        const slot = slots.at(-1);
        // Only the very next prediction may reuse a confirmed two-step prefix.
        // A known step bypasses this wrapper, so also require a contiguous slot.
        const reuse = reuseSettledPair && settled && slot.frame === restoredFrom &&
          slot.inputs.length === 2 && slot.frame + 2 === frame;
        restoredFrom = null;
        if (reuse) return;
      }
      await core.save(frame);
      slots.push({frame, inputs:[]});
      if (slots.length > 4) slots.shift();
    },
    async step(frame,masks) {
      const slot = slots.at(-1);
      assert.equal(frame,slot.frame + slot.inputs.length + 1);
      const result = await core.step(frame,masks);
      slot.inputs.push(masks);
      return result;
    },
    async restore(frame) {
      const index = slots.findLastIndex(slot=>slot.frame<=frame);
      assert(index>=0,'Missing checkpoint before correction');
      const slot = slots[index], count = frame-slot.frame;
      assert(count<=slot.inputs.length,'Missing inputs before correction');
      await core.restore(slot.frame,slots.length-1-index);
      restoredFrom=frame;
      replay=true;
      slots.length=index+1;
      slot.inputs.length=count;
      for(let i=0;i<count;i++) await core.step(slot.frame+i+1,slot.inputs[i]);
    },
    async resume() {
      await core.resume();
      replay=false;
    }
  };
};
