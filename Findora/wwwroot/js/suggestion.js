(function () {
  'use strict';

  var form = document.getElementById('suggestForm');
  var governorate = document.getElementById('suggGovernorate');
  var city = document.getElementById('suggCity');
  if (!form || !governorate || !city) return;

  var $ = function (id) { return document.getElementById(id); };
  var pv = { card: $('pvCard'), name: $('pvName'), type: $('pvType'), icon: $('pvIcon'), where: $('pvWhere'), chips: $('pvChips') };
  var nameInput = form.querySelector('[name="Name"]');

  function selectedText(select) {
    var option = select.options[select.selectedIndex];
    return option && option.value ? option.textContent.trim() : '';
  }

  /* ---------- Live preview ---------- */
  function updatePreview() {
    var name = nameInput ? nameInput.value.trim() : '';
    pv.name.textContent = name || 'Place name';

    var type = form.querySelector('input[name="Type"]:checked');
    pv.type.textContent = type ? type.dataset.label : 'Type';
    pv.icon.className = 'bi bi-' + (type ? type.dataset.icon : 'geo-alt');

    var parts = [selectedText(city), selectedText(governorate)].filter(Boolean);
    pv.where.textContent = parts.length ? parts.join(', ') : 'City, Governorate';

    var checked = Array.prototype.slice.call(form.querySelectorAll('input[name="SelectedAmenityIds"]:checked'));
    pv.chips.innerHTML = '';
    checked.slice(0, 4).forEach(function (box) {
      var label = form.querySelector('label[for="' + box.id + '"]');
      var chip = document.createElement('span');
      chip.className = 'sg-pv-chip';
      chip.textContent = label ? label.textContent.trim() : '';
      pv.chips.appendChild(chip);
    });
    if (checked.length > 4) {
      var more = document.createElement('span');
      more.className = 'sg-pv-chip';
      more.textContent = '+' + (checked.length - 4);
      pv.chips.appendChild(more);
    }

    pv.card.classList.toggle('is-empty', !name);
  }

  form.addEventListener('input', updatePreview);
  form.addEventListener('change', updatePreview);

  /* ---------- Cities load after a governorate is picked ---------- */
  function setOnly(text) {
    city.innerHTML = '';
    var option = document.createElement('option');
    option.value = '';
    option.textContent = text;
    city.appendChild(option);
  }

  governorate.addEventListener('change', async function () {
    var governorateId = governorate.value;

    if (!governorateId) {
      setOnly('Select a governorate first');
      city.disabled = true;
      updatePreview();
      return;
    }

    setOnly('Loading cities...');
    city.disabled = true;

    try {
      var response = await fetch('/Account/GetCities?governorateId=' + encodeURIComponent(governorateId));
      if (!response.ok) throw new Error('Failed to load cities');

      var cities = await response.json();
      setOnly(cities.length ? 'Choose a city' : 'No cities yet');

      cities.forEach(function (c) {
        var option = document.createElement('option');
        option.value = c.id;
        option.textContent = c.name;
        city.appendChild(option);
      });

      city.disabled = cities.length === 0;
    } catch (error) {
      console.error(error);
      setOnly('Could not load cities');
    }
    updatePreview();
  });

  /* ---------- One click = one suggestion ---------- */
  form.addEventListener('submit', function () {
    // Let jQuery validation stop the submit first; only lock the button when the form is really going out.
    if (window.jQuery && jQuery.fn.valid && !jQuery(form).valid()) return;
    var button = $('suggestSubmit');
    if (!button) return;
    setTimeout(function () {
      button.disabled = true;
      button.textContent = 'Sending...';
    }, 0);
  });

  updatePreview();
})();
