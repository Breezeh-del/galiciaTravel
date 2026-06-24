(() => {
  const tripConfig = document.querySelector('#tripConfig');
  const currency = tripConfig?.dataset.currency || 'EUR';
  const euro = new Intl.NumberFormat('es-ES', { style: 'currency', currency });
  const tripStart = new Date(tripConfig?.dataset.startDate);
  const tripEnd = new Date(tripConfig?.dataset.endDate);
  const committed = Number(tripConfig?.dataset.committed || 0);
  const maximum = Number(tripConfig?.dataset.maximum || 0);
  const storageKey = `${tripConfig?.dataset.tripId || 'trip'}-expenses`;

  const showToast = message => {
    const toast = document.querySelector('#toast');
    toast.textContent = message;
    toast.classList.add('show');
    window.setTimeout(() => toast.classList.remove('show'), 2200);
  };

  const updateCountdown = () => {
    const now = new Date();
    const days = document.querySelector('#countdownDays');
    const label = document.querySelector('#countdownLabel');
    if (!days || !label) return;

    if (now < tripStart) {
      days.textContent = Math.ceil((tripStart - now) / 86400000).toString();
      label.textContent = 'días para despegar';
    } else if (now <= tripEnd) {
      days.textContent = Math.max(1, Math.ceil((tripEnd - now) / 86400000)).toString();
      label.textContent = 'días de aventura por delante';
    } else {
      days.textContent = '✓';
      label.textContent = 'un viaje para recordar';
    }
  };

  document.querySelectorAll('[data-filter-group="days"] button').forEach(button => {
    button.addEventListener('click', () => {
      button.parentElement.querySelectorAll('button').forEach(item => item.classList.remove('active'));
      button.classList.add('active');
      const filter = button.dataset.filter;
      document.querySelectorAll('.day-card').forEach(card => {
        card.hidden = filter !== 'all' && card.dataset.country !== filter;
      });
    });
  });

  let daysExpanded = false;
  document.querySelector('#expandAllDays')?.addEventListener('click', event => {
    daysExpanded = !daysExpanded;
    document.querySelectorAll('.day-card:not([hidden])').forEach(day => { day.open = daysExpanded; });
    event.currentTarget.textContent = daysExpanded ? 'Cerrar todo' : 'Abrir todo';
  });

  document.querySelectorAll('[data-tab-group="bookings"] button').forEach(button => {
    button.addEventListener('click', () => {
      button.parentElement.querySelectorAll('button').forEach(item => item.classList.remove('active'));
      button.classList.add('active');
      document.querySelectorAll('[data-panel]').forEach(panel => panel.classList.toggle('active', panel.dataset.panel === button.dataset.tab));
    });
  });

  document.querySelectorAll('.activity-guide').forEach(guide => {
    guide.addEventListener('toggle', () => {
      if (!guide.open || guide.querySelector('.activity-guide-content')) return;

      const content = document.createElement('div');
      content.className = 'activity-guide-content';
      const overview = document.createElement('p');
      overview.textContent = guide.dataset.overview;
      const label = document.createElement('strong');
      label.textContent = 'En qué fijarte';
      const highlights = document.createElement('ul');
      JSON.parse(guide.dataset.highlights || '[]').forEach(text => {
        const item = document.createElement('li');
        item.textContent = text;
        highlights.appendChild(item);
      });
      content.append(overview, label, highlights);
      guide.appendChild(content);
    });
  });

  const searchDrawer = document.querySelector('#searchDrawer');
  const searchInput = document.querySelector('#globalSearch');
  const searchStatus = document.querySelector('#searchStatus');
  const openSearch = () => {
    searchDrawer.hidden = false;
    window.setTimeout(() => searchInput.focus(), 50);
  };
  const closeSearch = () => {
    searchDrawer.hidden = true;
    searchInput.value = '';
    document.querySelectorAll('.searchable').forEach(item => item.classList.remove('search-hidden', 'search-match'));
  };
  document.querySelector('#searchToggle')?.addEventListener('click', openSearch);
  document.querySelector('#searchClose')?.addEventListener('click', closeSearch);
  searchInput?.addEventListener('input', () => {
    const query = searchInput.value.trim().toLocaleLowerCase('es');
    let matches = 0;
    document.querySelectorAll('.searchable').forEach(item => {
      const searchable = (item.dataset.search || item.textContent).toLocaleLowerCase('es');
      const isMatch = !query || searchable.includes(query);
      item.classList.toggle('search-hidden', !isMatch);
      item.classList.toggle('search-match', query.length > 1 && isMatch);
      if (query && isMatch) matches += 1;
    });
    searchStatus.textContent = query ? `${matches} resultados encontrados` : 'Escribe para filtrar días, lugares y reservas.';
  });

  const getExpenses = () => {
    try { return JSON.parse(localStorage.getItem(storageKey)) || []; }
    catch { return []; }
  };
  const saveExpenses = expenses => localStorage.setItem(storageKey, JSON.stringify(expenses));
  const categoryIcon = category => ({
    'Comida': '🍜', 'Cafés': '☕', 'Transporte local': '🚕', 'Transporte largo': '🚆',
    'Actividades': '🎟️', 'Compras': '🛍️', 'Extras': '✨', 'Lavandería': '🧺', 'Otros': '◆'
  }[category] || '◆');

  const renderExpenses = () => {
    const list = document.querySelector('#expenseList');
    const expenses = getExpenses();
    const spent = expenses.reduce((total, expense) => total + Number(expense.amount), 0);
    const remaining = maximum - committed - spent;
    const percentage = Math.min(100, ((committed + spent) / maximum) * 100);

    document.querySelector('#remainingBudget').textContent = euro.format(remaining);
    document.querySelector('#remainingQuick').textContent = euro.format(remaining);
    document.querySelector('#spentTrip').textContent = euro.format(spent);
    document.querySelector('#budgetProgress').style.width = `${percentage}%`;

    if (!expenses.length) {
      list.innerHTML = '<div class="empty-state"><span>€</span><strong>Aún no hay gastos del viaje</strong><p>Los gastos que añadas se guardan en este dispositivo.</p></div>';
      return;
    }

    list.innerHTML = expenses
      .sort((a, b) => b.date.localeCompare(a.date))
      .map(expense => `<article class="expense-item"><span class="expense-icon">${categoryIcon(expense.category)}</span><div><strong>${escapeHtml(expense.description)}</strong><small>${escapeHtml(expense.category)} · ${formatDate(expense.date)}</small></div><b>${euro.format(expense.amount)}</b><button type="button" data-delete-expense="${expense.id}" aria-label="Eliminar gasto">×</button></article>`)
      .join('');

    list.querySelectorAll('[data-delete-expense]').forEach(button => {
      button.addEventListener('click', () => {
        saveExpenses(getExpenses().filter(expense => expense.id !== button.dataset.deleteExpense));
        renderExpenses();
        showToast('Gasto eliminado');
      });
    });
  };

  const escapeHtml = value => String(value).replace(/[&<>'"]/g, character => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', "'": '&#39;', '"': '&quot;' }[character]));
  const formatDate = value => new Intl.DateTimeFormat('es-ES', { day: '2-digit', month: 'short' }).format(new Date(`${value}T12:00:00`));
  const expenseDialog = document.querySelector('#expenseDialog');
  const expenseForm = document.querySelector('#expenseForm');
  document.querySelector('#addExpenseButton')?.addEventListener('click', () => {
    expenseForm.elements.date.value = new Date().toISOString().slice(0, 10);
    expenseDialog.showModal();
  });
  expenseForm?.addEventListener('submit', event => {
    event.preventDefault();
    if (!expenseForm.reportValidity()) return;
    const form = new FormData(expenseForm);
    const expenses = getExpenses();
    expenses.push({
      id: crypto.randomUUID ? crypto.randomUUID() : Date.now().toString(),
      description: form.get('description').toString().trim(),
      amount: Number(form.get('amount')),
      date: form.get('date').toString(),
      category: form.get('category').toString()
    });
    saveExpenses(expenses);
    expenseForm.reset();
    expenseDialog.close();
    renderExpenses();
    showToast('Gasto guardado en tu móvil');
  });

  const sections = [...document.querySelectorAll('main > section[id]')];
  const navLinks = [...document.querySelectorAll('.bottom-nav a')];
  const observer = new IntersectionObserver(entries => {
    const visible = entries.filter(entry => entry.isIntersecting).sort((a, b) => b.intersectionRatio - a.intersectionRatio)[0];
    if (!visible) return;
    navLinks.forEach(link => link.classList.toggle('active', link.getAttribute('href') === `#${visible.target.id}`));
  }, { rootMargin: '-20% 0px -65% 0px', threshold: [0, .25, .5] });
  sections.forEach(section => observer.observe(section));

  updateCountdown();
  renderExpenses();
  if ('serviceWorker' in navigator) window.addEventListener('load', () => navigator.serviceWorker.register('/service-worker.js'));
})();
