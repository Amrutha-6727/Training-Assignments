(() => {
  const entryScene = document.querySelector("#entryScene");
  const entryPhoto = document.querySelector("#entryPhoto");
  const enterButton = document.querySelector("#enterButton");
  const entryLoader = document.querySelector("#entryLoader");
  const portal = document.querySelector("#portal");
  const portalSkip = document.querySelector("#portalSkip");
  const menuToggle = document.querySelector("#menuToggle");
  const fullMenu = document.querySelector("#fullMenu");
  const siteHeader = document.querySelector("#siteHeader");
  const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  let entering = false;
  let entryFinished = false;
  let entryTimers = [];
  let menuCloseTimer = 0;

  const closeMenu = () => {
    window.clearTimeout(menuCloseTimer);
    fullMenu.classList.remove("is-open");
    fullMenu.classList.add("is-closing");
    fullMenu.inert = true;
    fullMenu.setAttribute("aria-hidden", "true");
    menuToggle.setAttribute("aria-expanded", "false");
    menuToggle.setAttribute("aria-label", "Open navigation menu");
    document.body.classList.remove("menu-open");
    menuCloseTimer = window.setTimeout(() => {
      fullMenu.hidden = true;
      fullMenu.classList.remove("is-closing");
    }, reduceMotion ? 1 : 550);
  };

  const openMenu = () => {
    window.clearTimeout(menuCloseTimer);
    fullMenu.hidden = false;
    fullMenu.inert = false;
    fullMenu.setAttribute("aria-hidden", "false");
    fullMenu.classList.remove("is-closing");
    menuToggle.setAttribute("aria-expanded", "true");
    menuToggle.setAttribute("aria-label", "Close navigation menu");
    document.body.classList.add("menu-open");
    window.requestAnimationFrame(() => {
      if (menuToggle.getAttribute("aria-expanded") === "true") fullMenu.classList.add("is-open");
    });
    fullMenu.querySelector("a")?.focus();
  };

  const updateEntryZoom = () => {
    if (!entryPhoto.naturalWidth || !entryPhoto.naturalHeight) return;
    const scene = entryScene.getBoundingClientRect();
    const imageScale = Math.max(scene.width / entryPhoto.naturalWidth, scene.height / entryPhoto.naturalHeight);
    const horizontalOverflow = scene.width - entryPhoto.naturalWidth * imageScale;
    const objectPositionX = horizontalOverflow < 0
      ? Math.min(1, Math.max(0, (scene.width / 2 - 566 * imageScale) / horizontalOverflow))
      : 0.5;
    const imageOffsetX = horizontalOverflow * objectPositionX;
    const imageOffsetY = (scene.height - entryPhoto.naturalHeight * imageScale) / 2;
    const screen = { centerX: 566, centerY: 312, width: 178, height: 296 };
    const appIcon = { centerX: 585, centerY: 300, width: 42, height: 46 };
    const screenCenterX = imageOffsetX + screen.centerX * imageScale;
    const screenCenterY = imageOffsetY + screen.centerY * imageScale;
    const screenWidth = screen.width * imageScale;
    const screenHeight = screen.height * imageScale;
    const appCenterX = imageOffsetX + appIcon.centerX * imageScale;
    const appCenterY = imageOffsetY + appIcon.centerY * imageScale;

    entryScene.style.setProperty("--hotspot-x", `${appCenterX}px`);
    entryScene.style.setProperty("--hotspot-y", `${appCenterY}px`);
    entryScene.style.setProperty("--hotspot-width", `${appIcon.width * imageScale}px`);
    entryScene.style.setProperty("--hotspot-height", `${appIcon.height * imageScale}px`);
    entryScene.style.setProperty("--entry-zoom", String(Math.max(scene.width / screenWidth, scene.height / screenHeight) * 1.04));
    entryScene.style.setProperty("--entry-shift-x", `${scene.width / 2 - screenCenterX}px`);
    entryScene.style.setProperty("--entry-shift-y", `${scene.height / 2 - screenCenterY}px`);
    entryPhoto.style.objectPosition = `${objectPositionX * 100}% center`;
    entryPhoto.style.transformOrigin = `${screenCenterX}px ${screenCenterY}px`;
  };

  const later = (fn, delay) => {
    const id = window.setTimeout(fn, delay);
    entryTimers.push(id);
  };

  const finishEntry = () => {
    if (entryFinished) return;
    entryFinished = true;
    entryTimers.forEach((id) => window.clearTimeout(id));
    document.body.classList.add("is-entered");
    document.body.classList.remove("is-portaling");
    entryScene.classList.add("is-leaving");
    entryScene.hidden = true;
    portal.classList.remove("is-live", "is-opening");
    portal.hidden = true;
    document.querySelector("#home").focus({ preventScroll: true });
  };

  const enterPortfolio = () => {
    if (entering) return;
    entering = true;
    enterButton.disabled = true;
    updateEntryZoom();

    if (reduceMotion) {
      finishEntry();
      return;
    }

    entryScene.classList.add("is-entering");
    document.body.classList.add("is-portaling");

    later(() => {
      const originX = entryScene.style.getPropertyValue("--hotspot-x") || "50%";
      const originY = entryScene.style.getPropertyValue("--hotspot-y") || "50%";
      portal.style.setProperty("--portal-x", originX);
      portal.style.setProperty("--portal-y", originY);
      portal.hidden = false;
      window.requestAnimationFrame(() => {
        portal.classList.add("is-live");
        portalSkip.focus();
      });
    }, 560);

    later(() => {
      entryScene.classList.add("is-leaving");
      window.setTimeout(() => {
        entryScene.hidden = true;
      }, 420);
    }, 1320);

    later(() => {
      document.body.classList.add("is-entered");
      portal.classList.add("is-opening");
    }, 1980);
    later(finishEntry, 2860);
  };

  portalSkip.addEventListener("click", finishEntry);
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && !portal.hidden) finishEntry();
  });

  enterButton.addEventListener("click", enterPortfolio);
  entryPhoto.addEventListener("load", () => {
    updateEntryZoom();
    entryLoader.hidden = true;
  });
  entryPhoto.addEventListener("error", () => {
    entryPhoto.hidden = true;
    entryScene.classList.add("entry-scene--image-fallback");
    entryLoader.hidden = true;
  });
  if (entryPhoto.complete) {
    if (entryPhoto.naturalWidth) {
      updateEntryZoom();
      entryLoader.hidden = true;
    } else {
      entryPhoto.dispatchEvent(new Event("error"));
    }
  }
  window.addEventListener("resize", updateEntryZoom, { passive: true });

  menuToggle.addEventListener("click", () => {
    if (menuToggle.getAttribute("aria-expanded") === "true") closeMenu();
    else openMenu();
  });
  fullMenu.addEventListener("click", (event) => {
    if (event.target.closest("a")) closeMenu();
  });
  document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && !fullMenu.hidden) {
      closeMenu();
      menuToggle.focus();
    }
  });

  const scrollProgress = document.querySelector("#scrollProgress");
  let scrollFrame = 0;
  const onScroll = () => {
    if (scrollFrame) return;
    scrollFrame = window.requestAnimationFrame(() => {
      scrollFrame = 0;
      const scrollableHeight = document.documentElement.scrollHeight - window.innerHeight;
      const progress = scrollableHeight > 0 ? Math.min(100, Math.max(0, (window.scrollY / scrollableHeight) * 100)) : 0;
      scrollProgress.style.setProperty("--scroll-progress", `${progress}%`);
      scrollProgress.querySelector("span").style.width = `${progress}%`;
      scrollProgress.setAttribute("aria-valuenow", String(Math.round(progress)));
      siteHeader.classList.toggle("is-scrolled", window.scrollY > 24);
    });
  };
  window.addEventListener("scroll", onScroll, { passive: true });
  window.addEventListener("resize", onScroll, { passive: true });
  onScroll();

  document.querySelectorAll(".skip-link").forEach((link) => {
    link.addEventListener("click", () => {
      if (!entryScene.hidden) enterPortfolio();
    });
  });

  document.querySelector("#currentYear").textContent = String(new Date().getFullYear());
})();
