const assert=require('node:assert/strict');
async function installScreenDirections(read,write,publishPair) {
  const hook=process.env.KOFXI_QR==='1'?require('./qr-edition.cjs').relocate(0x3a628c):0x3a628c, stub=0x3a6740;
  const jump=address=>0x08000000+(address>>>2);
  const body=[
    0x96890000, // lhu t1,0(s4)   native flags at this producer invocation
    0xad090060, // sw t1,96(t0)   flags for P1/P2 at mailbox +96/+100
    0x31290005, // andi t1,t1,5   native bit 0 and horizontal table bit 2
    0x2529ffff, // addiu t1,t1,-1
    0x11200003, // beq t1,zero,check_horizontal  (flags & 5 == 1)
    0x2529fffd, // addiu t1,t1,-3                (delay slot)
    0x15200007, // bne t1,zero,store             (flags & 5 != 4)
    0x00000000,
    0x3069000c, // check_horizontal: andi t1,v1,12
    0x11200004, // beq t1,zero,store
    0x2529fff4, // addiu t1,t1,-12
    0x11200002, // beq t1,zero,store             (both directions held)
    0x00000000,
    0x3863000c, // xori v1,v1,12                 (exactly one held)
    jump(hook+8), // store: resume original producer sequence/counters
    0xad03001c  // sw v1,28(t0)                   (original store)
  ];
  assert.equal(await read(hook),0x8d030014);
  assert.equal(await read(hook+4),0xad03001c);
  if(process.env.U6_PAIR==='1'){
    assert(process.env.KOFXI_QR==='1'&&process.env.KOFXI_MEMBER_START==='1'&&
      hook===0x3a728c&&jump(stub)===0x080e99d0&&typeof publishPair==='function','Expected QR pair');
  }
  for (let i=0;i<body.length;i++) assert.equal(await read(stub+4*i),0);
  for (let i=0;i<body.length;i++) await write(stub+4*i,body[i]);
  for (let i=0;i<body.length;i++) assert.equal(await read(stub+4*i),body[i]);
  if(process.env.U6_PAIR==='1')await publishPair(hook,0x8d030014,jump(stub));
  else{
  await write(hook+4,0x8d030014); // original mask load in the jump delay slot
  await write(hook,jump(stub));
  }
  assert.equal(await read(hook+4),0x8d030014);
  assert.equal(await read(hook),jump(stub));
}
function screenMask(mask,flags) {
  const horizontal=mask & 12;
  const flip=(flags & 5)===1 || (flags & 5)===4;
  return flip && (horizontal===4 || horizontal===8) ? mask^12 : mask;
}
module.exports={installScreenDirections,screenMask};
