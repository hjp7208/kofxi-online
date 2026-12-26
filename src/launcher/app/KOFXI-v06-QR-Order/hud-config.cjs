'use strict';

// Display preference of this PC only. Never include it in the room agreement.
module.exports = function hudPosition(request) {
  const choice = request.hudPosition;
  if (choice === undefined) return 'top';
  if (!['top', 'bottom', 'off'].includes(choice))
    throw new Error('Invalid hudPosition (top, bottom, off)');
  return choice;
};
