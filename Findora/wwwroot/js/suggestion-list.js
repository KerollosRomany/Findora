(function () {
  'use strict';

  var filters = document.getElementById('sgFilters');
  var list = document.getElementById('sgCards');
  if (!filters || !list) return;

  var buttons = Array.prototype.slice.call(filters.querySelectorAll('[data-filter]'));
  var cards = Array.prototype.slice.call(list.querySelectorAll('.sg-card'));
  var none = document.getElementById('sgNone');

  function apply(value) {
    var visible = 0;
    cards.forEach(function (card) {
      var show = value === 'all' || card.dataset.status === value;
      card.hidden = !show;
      if (show) visible++;
    });
    if (none) none.hidden = visible !== 0;

    buttons.forEach(function (button) {
      var active = button.dataset.filter === value;
      button.classList.toggle('is-active', active);
      button.setAttribute('aria-pressed', active ? 'true' : 'false');
    });
  }

  buttons.forEach(function (button) {
    button.addEventListener('click', function () { apply(button.dataset.filter); });
  });
})();
