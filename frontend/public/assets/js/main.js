/*!
 * Landing — uicookies.com
 * Vanilla JS (Bootstrap 5). No jQuery.
 */
(function () {
  "use strict";

  var prefersReducedMotion = window.matchMedia &&
    window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  // Page loader
  function initLoader() {
    var loader = document.getElementById('pb_loader');
    if (!loader) return;
    setTimeout(function () {
      loader.classList.remove('show');
    }, 700);
  }

  // Navbar state on scroll (scrolled / awake / sleep)
  function initScrollNavbar() {
    var navbar = document.querySelector('.pb_navbar');
    if (!navbar) return;
    var scrollWrap = document.querySelector('.js-scroll-wrap');

    function onScroll() {
      var st = window.pageYOffset || document.documentElement.scrollTop;

      if (st > 150) {
        navbar.classList.add('scrolled');
      } else {
        navbar.classList.remove('scrolled', 'sleep');
      }

      if (st > 350) {
        navbar.classList.add('awake');
        if (scrollWrap) scrollWrap.classList.add('sleep');
      } else {
        if (navbar.classList.contains('awake')) {
          navbar.classList.remove('awake');
          navbar.classList.add('sleep');
        }
        if (scrollWrap) scrollWrap.classList.remove('sleep');
      }
    }

    var ticking = false;
    window.addEventListener('scroll', function () {
      if (ticking) return;
      ticking = true;
      window.requestAnimationFrame(function () {
        onScroll();
        ticking = false;
      });
    }, { passive: true });
    onScroll();
  }

  // Smooth scroll for in-page anchors + close mobile menu after click
  function initSmoothScroll() {
    var collapseEl = document.getElementById('probootstrap-navbar');
    var toggler = document.querySelector('.navbar-toggler');

    var links = document.querySelectorAll(
      ".smoothscroll[href^='#'], #probootstrap-navbar ul li a[href^='#']"
    );

    Array.prototype.forEach.call(links, function (link) {
      link.addEventListener('click', function (e) {
        var hash = link.getAttribute('href');
        if (!hash || hash === '#') return;
        var target = document.querySelector(hash);
        if (!target) return;

        e.preventDefault();
        target.scrollIntoView({
          behavior: prefersReducedMotion ? 'auto' : 'smooth',
          block: 'start'
        });
        history.replaceState(null, '', hash);

        // Close the mobile collapse menu if open
        if (collapseEl && collapseEl.classList.contains('show') &&
            toggler && getComputedStyle(toggler).display !== 'none' &&
            window.bootstrap && window.bootstrap.Collapse) {
          window.bootstrap.Collapse.getOrCreateInstance(collapseEl).hide();
        }
      });
    });
  }

  // Testimonial slider (synced content + author nav) — replaces slick
  function initTestimonialSlider() {
    var root = document.querySelector('.pb_slide_testimonial_sync_v1');
    if (!root) return;
    var content = root.querySelector('.js-pb_slider_content2');
    var nav = root.querySelector('.js-pb_slider_nav2');
    if (!content || !nav) return;

    var slides = content.querySelectorAll('.pb_ts-slide');
    var authors = nav.querySelectorAll('.author');
    if (!slides.length) return;

    function show(index) {
      for (var i = 0; i < slides.length; i++) {
        slides[i].classList.toggle('is-active', i === index);
      }
      for (var j = 0; j < authors.length; j++) {
        authors[j].classList.toggle('is-current', j === index);
      }
    }

    Array.prototype.forEach.call(authors, function (author, index) {
      author.setAttribute('role', 'button');
      author.setAttribute('tabindex', '0');
      author.addEventListener('click', function () { show(index); });
      author.addEventListener('keydown', function (e) {
        if (e.key === 'Enter' || e.key === ' ') {
          e.preventDefault();
          show(index);
        }
      });
    });

    show(0);
  }

  function init() {
    initLoader();
    initScrollNavbar();
    initSmoothScroll();
    initTestimonialSlider();
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', init);
  } else {
    init();
  }
})();
