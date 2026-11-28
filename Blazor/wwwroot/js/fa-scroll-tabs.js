// Fran reusable floating Left/Right scroll arrow controller for FaScrollableTabBar
// Non-reparenting (Blazor-DOM safe): binds listeners/observers without moving elements.
(function () {
  if (window.__faScrollTabsInit) return;
  window.__faScrollTabsInit = true;

  var bound = new WeakSet();
  var resizeObserver = typeof ResizeObserver !== 'undefined'
    ? new ResizeObserver(function (entries) {
        for (var i = 0; i < entries.length; i++) {
          var shell = entries[i].target.closest('[data-fa-scroll-tabs]');
          if (shell) syncArrows(shell);
        }
      })
    : null;

  function prefersReducedMotion() {
    return window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  }

  function syncArrows(shell) {
    var track = shell.querySelector('[data-fa-scroll-tabs-track]');
    var prev = shell.querySelector('[data-fa-scroll-prev]');
    var next = shell.querySelector('[data-fa-scroll-next]');
    if (!track || !prev || !next) return;

    var maxScroll = Math.max(0, track.scrollWidth - track.clientWidth);
    var canPrev = maxScroll > 2 && track.scrollLeft > 2;
    var canNext = maxScroll > 2 && track.scrollLeft < maxScroll - 2;

    var prevWasFocused = document.activeElement === prev;
    var nextWasFocused = document.activeElement === next;

    prev.disabled = !canPrev;
    next.disabled = !canNext;
    shell.classList.toggle('fa-has-scroll-overflow', maxScroll > 2);

    if (prevWasFocused && prev.disabled && !next.disabled) {
      next.focus();
    } else if (nextWasFocused && next.disabled && !prev.disabled) {
      prev.focus();
    }
  }

  function scrollTrack(shell, direction) {
    var track = shell.querySelector('[data-fa-scroll-tabs-track]');
    if (!track) return;
    var step = Math.max(180, Math.round(track.clientWidth * 0.65));
    track.scrollBy({
      left: direction * step,
      behavior: prefersReducedMotion() ? 'auto' : 'smooth'
    });
  }

  function bindShell(shell) {
    if (!shell || bound.has(shell)) return;
    var track = shell.querySelector('[data-fa-scroll-tabs-track]');
    var prev = shell.querySelector('[data-fa-scroll-prev]');
    var next = shell.querySelector('[data-fa-scroll-next]');
    if (!track || !prev || !next) return;

    bound.add(shell);

    var rafId = 0;
    function scheduleSync() {
      if (rafId) return;
      rafId = window.requestAnimationFrame(function () {
        rafId = 0;
        syncArrows(shell);
      });
    }

    prev.addEventListener('click', function () { scrollTrack(shell, -1); });
    next.addEventListener('click', function () { scrollTrack(shell, 1); });
    track.addEventListener('scroll', scheduleSync, { passive: true });
    if (resizeObserver) {
      resizeObserver.observe(track);
      resizeObserver.observe(shell);
    }

    syncArrows(shell);
    window.setTimeout(function () { syncArrows(shell); }, 120);
  }

  function scan() {
    var shells = document.querySelectorAll('[data-fa-scroll-tabs]');
    for (var i = 0; i < shells.length; i++) {
      bindShell(shells[i]);
      syncArrows(shells[i]);
    }
  }

  document.addEventListener('click', function (e) {
    var tab = e.target && e.target.closest && e.target.closest('[data-fa-scroll-tabs-track] [role="tab"], [data-fa-scroll-tabs-track] button');
    if (tab && typeof tab.scrollIntoView === 'function') {
      tab.scrollIntoView({
        behavior: prefersReducedMotion() ? 'auto' : 'smooth',
        block: 'nearest',
        inline: 'nearest',
        container: 'nearest'
      });
      var shell = tab.closest('[data-fa-scroll-tabs]');
      if (shell) window.setTimeout(function () { syncArrows(shell); }, 180);
    }
  }, true);

  window.addEventListener('resize', scan, { passive: true });

  var mo = new MutationObserver(scan);
  if (document.body) {
    mo.observe(document.body, { childList: true, subtree: true });
  } else {
    document.addEventListener('DOMContentLoaded', function () {
      mo.observe(document.body, { childList: true, subtree: true });
      scan();
    });
  }

  scan();
})();
