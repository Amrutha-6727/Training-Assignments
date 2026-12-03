(() => {
  const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  const legacyDiscover = document.querySelector("#legacyDiscover");
  const legacyMore = document.querySelector("#legacyMore");
  const legacyDiscoverLabel = document.querySelector("#legacyDiscoverLabel");
  legacyDiscover.addEventListener("click", () => {
    const expanded = legacyDiscover.getAttribute("aria-expanded") === "true";
    legacyDiscover.setAttribute("aria-expanded", String(!expanded));
    legacyMore.hidden = expanded;
    legacyDiscoverLabel.textContent = expanded ? "Discover more" : "Close details";
  });

  const legacyHotspot = document.querySelector(".legacy-hotspot");
  const legacyHotspotNote = document.querySelector("#legacyHotspotNote");
  legacyHotspot.addEventListener("click", () => {
    const expanded = legacyHotspot.getAttribute("aria-expanded") === "true";
    legacyHotspot.setAttribute("aria-expanded", String(!expanded));
    legacyHotspotNote.hidden = expanded;
  });

  const journeyMilestones = [
    {
      period: "THE BEGINNING",
      title: "A legacy is born.",
      description: "Bajaj Auto describes its journey as beginning with a simple ambition: to keep India moving.",
      image: "https://bau-p-001.sitecorecontenthub.cloud/api/public/content/prod-176813-milestone-images-04"
    },
    {
      period: "OVER TWO DECADES",
      title: "From trading to manufacturing.",
      description: "Bajaj Auto's official account describes its move from trading vehicles to manufacturing them over two decades.",
      image: "https://bau-p-001.sitecorecontenthub.cloud/api/public/content/prod-176837-milestone-images-08"
    },
    {
      period: "THE 80-YEAR ROAD",
      title: "A road to expertise.",
      description: "“The 80-Year Road To Expertise” is the title Bajaj Auto uses for its company history.",
      image: "https://bau-p-001.sitecorecontenthub.cloud/api/public/content/prod-176866-milestone-images-03"
    },
    {
      period: "100+ COUNTRIES",
      title: "Across roads and borders.",
      description: "Bajaj Auto's official homepage says its motorcycles are sold in more than 100 countries.",
      image: "https://bau-p-001.sitecorecontenthub.cloud/api/public/content/prod-176835-milestone-images-10"
    }
  ];
  const journeyMarkers = Array.from(document.querySelectorAll(".journey-marker"));
  const journeyTrack = document.querySelector(".journey-track");
  const journeyPanel = document.querySelector("#journeyPanel");
  const journeyPeriod = document.querySelector("#journeyPeriod");
  const journeyTitle = document.querySelector("#journeyMilestoneTitle");
  const journeyDescription = document.querySelector("#journeyDescription");
  const journeyChapter = document.querySelector("#journeyChapter");
  const journeyProgress = document.querySelector("#journeyProgress");
  const journeyImage = document.querySelector("#journeyImage");
  const journeyCinema = document.querySelector(".journey-cinema");
  const journeyImageStatus = document.querySelector("#journeyImageStatus");
  let journeyImageRequest = 0;
  let journeyTransitionTimer = 0;

  const selectJourneyChapter = (selectedIndex, focusMarker = false) => {
    const milestone = journeyMilestones[selectedIndex];
    if (!milestone) return;

    journeyMarkers.forEach((marker, index) => {
      const selected = index === selectedIndex;
      marker.classList.toggle("is-active", selected);
      marker.setAttribute("aria-selected", String(selected));
      marker.tabIndex = selected ? 0 : -1;
      if (selected && focusMarker) marker.focus();
    });

    const selectedMarker = journeyMarkers[selectedIndex];
    journeyPanel.setAttribute("aria-labelledby", selectedMarker.id);
    if (journeyTrack.scrollWidth > journeyTrack.clientWidth) {
      journeyTrack.scrollTo({
        left: selectedMarker.offsetLeft - (journeyTrack.clientWidth - selectedMarker.offsetWidth) / 2,
        behavior: reduceMotion ? "auto" : "smooth"
      });
    }
    journeyPeriod.textContent = milestone.period;
    journeyTitle.textContent = milestone.title;
    journeyDescription.textContent = milestone.description;
    journeyChapter.textContent = `CHAPTER ${String(selectedIndex + 1).padStart(2, "0")} / ${String(journeyMilestones.length).padStart(2, "0")}`;
    journeyProgress.style.width = `${((selectedIndex + 1) / journeyMilestones.length) * 100}%`;
    journeyImageStatus.textContent = "";

    window.clearTimeout(journeyTransitionTimer);
    journeyPanel.classList.remove("is-changing");
    void journeyPanel.offsetWidth;
    journeyPanel.classList.add("is-changing");
    journeyTransitionTimer = window.setTimeout(() => journeyPanel.classList.remove("is-changing"), 500);

    const requestId = ++journeyImageRequest;
    journeyCinema.classList.add("is-changing");
    const nextImage = new Image();
    nextImage.addEventListener("load", () => {
      if (requestId !== journeyImageRequest) return;
      journeyImage.src = milestone.image;
      journeyImage.alt = `Official Bajaj Auto milestone image for ${milestone.period.toLowerCase()}.`;
      journeyCinema.classList.remove("is-changing");
    }, { once: true });
    nextImage.addEventListener("error", () => {
      if (requestId !== journeyImageRequest) return;
      journeyCinema.classList.remove("is-changing");
      journeyImageStatus.textContent = "The selected official timeline image could not be loaded.";
    }, { once: true });
    nextImage.src = milestone.image;
  };

  journeyMarkers.forEach((marker, index) => {
    marker.addEventListener("click", () => selectJourneyChapter(index));
    marker.addEventListener("keydown", (event) => {
      let nextIndex = index;
      if (event.key === "ArrowRight") nextIndex = (index + 1) % journeyMarkers.length;
      else if (event.key === "ArrowLeft") nextIndex = (index - 1 + journeyMarkers.length) % journeyMarkers.length;
      else if (event.key === "Home") nextIndex = 0;
      else if (event.key === "End") nextIndex = journeyMarkers.length - 1;
      else return;
      event.preventDefault();
      selectJourneyChapter(nextIndex, true);
    });
  });
  document.querySelector("#journeyPrevious").addEventListener("click", () => {
    const activeIndex = journeyMarkers.findIndex((marker) => marker.getAttribute("aria-selected") === "true");
    selectJourneyChapter((activeIndex - 1 + journeyMarkers.length) % journeyMarkers.length);
  });
  document.querySelector("#journeyNext").addEventListener("click", () => {
    const activeIndex = journeyMarkers.findIndex((marker) => marker.getAttribute("aria-selected") === "true");
    selectJourneyChapter((activeIndex + 1) % journeyMarkers.length);
  });
  journeyImage.addEventListener("error", () => {
    journeyImageStatus.textContent = "The selected official timeline image could not be loaded.";
  });
  selectJourneyChapter(0);

  const sectors = {
    mobility: {
      number: "01 / MOBILITY",
      title: "Move the world forward.",
      preview: "Bajaj Auto: motorcycles and three-wheelers.",
      text: "Bajaj Auto's official website covers its motorcycles and three-wheelers, with current company and product information.",
      href: "https://www.bajajauto.com/",
      link: "Explore Bajaj Auto"
    },
    finance: {
      number: "02 / FINANCIAL SERVICES",
      title: "Possibility, in every plan.",
      preview: "Bajaj Finserv: financial products and services.",
      text: "Bajaj Finserv's official website presents its current financial products and services.",
      href: "https://www.bajajfinserv.in/",
      link: "Explore Bajaj Finserv"
    },
    electricals: {
      number: "03 / ELECTRICALS",
      title: "Thoughtful design for everyday life.",
      preview: "Bajaj Electricals: home and electrical products.",
      text: "Bajaj Electricals' official website currently features fans, air coolers and other home products.",
      href: "https://www.bajajelectricals.com/",
      link: "Explore Bajaj Electricals"
    },
    consumer: {
      number: "04 / CONSUMER CARE",
      title: "Made for everyday rituals.",
      preview: "Bajaj Consumer Care: current brands and products.",
      text: "Bajaj Consumer Care's official website is the source for its current company, brands and product information.",
      href: "https://www.bajajconsumercare.com/",
      link: "Explore Bajaj Consumer Care"
    },
    industry: {
      number: "05 / INDUSTRY",
      title: "Enterprise and making.",
      preview: "Explore the official Group directory for verified details.",
      text: "For verified company names, business descriptions and relationships in this area, consult the official Bajaj Group directory. No specific company affiliation is assumed here.",
      href: "https://www.bajajgroup.com/",
      link: "Explore the Bajaj Group"
    },
    sugar: {
      number: "06 / SUGAR & AGRICULTURE",
      title: "A wider landscape.",
      preview: "Explore the official Group directory for verified details.",
      text: "For verified company names, business descriptions and relationships in this area, consult the official Bajaj Group directory. No specific company affiliation is assumed here.",
      href: "https://www.bajajgroup.com/",
      link: "Explore the Bajaj Group"
    }
  };

  const dialog = document.querySelector("#universeDialog");
  const dialogIndex = document.querySelector("#universeDialogIndex");
  const dialogTitle = document.querySelector("#universeDialogTitle");
  const dialogText = document.querySelector("#universeDialogText");
  const dialogLink = document.querySelector("#universeDialogLink");
  const dialogClose = dialog.querySelector(".universe-dialog__close");
  let dialogTrigger = null;

  document.querySelectorAll(".universe-node").forEach((node) => {
    const sector = sectors[node.dataset.sector];
    if (sector) node.querySelector(".universe-node__preview").textContent = sector.preview;
    node.addEventListener("click", () => {
      if (!sector) return;
      dialogTrigger = node;
      dialogIndex.textContent = sector.number;
      dialogTitle.textContent = sector.title;
      dialogText.textContent = sector.text;
      dialogLink.href = sector.href;
      const linkLabel = document.createTextNode(sector.link);
      const linkIcon = document.createElement("i");
      linkIcon.className = "bi bi-arrow-up-right";
      linkIcon.setAttribute("aria-hidden", "true");
      dialogLink.replaceChildren(linkLabel, document.createTextNode(" "), linkIcon);
      dialog.hidden = false;
      document.body.classList.add("dialog-open");
      dialogClose.focus();
    });
  });

  const closeDialog = () => {
    if (dialog.hidden) return;
    dialog.hidden = true;
    document.body.classList.remove("dialog-open");
    dialogTrigger?.focus();
    dialogTrigger = null;
  };
  dialog.addEventListener("click", (event) => {
    if (event.target.closest("[data-dialog-close]")) closeDialog();
  });
  document.addEventListener("keydown", (event) => {
    if (dialog.hidden) return;
    if (event.key === "Escape") {
      closeDialog();
      return;
    }
    if (event.key === "Tab") {
      const dialogLinkIsFocused = document.activeElement === dialogLink;
      const dialogCloseIsFocused = document.activeElement === dialogClose;
      if ((event.shiftKey && dialogCloseIsFocused) || (!event.shiftKey && dialogLinkIsFocused)) {
        event.preventDefault();
        (event.shiftKey ? dialogLink : dialogClose).focus();
      }
    }
  });

  const valueCards = Array.from(document.querySelectorAll(".values-card"));
  valueCards.forEach((card) => {
    card.addEventListener("click", () => {
      valueCards.forEach((item) => {
        const selected = item === card;
        item.classList.toggle("is-active", selected);
        item.setAttribute("aria-pressed", String(selected));
      });
    });
  });

  if (!reduceMotion && window.matchMedia("(hover: hover) and (pointer: fine)").matches) {
    document.querySelectorAll("[data-tilt]").forEach((surface) => {
      surface.addEventListener("pointermove", (event) => {
        const bounds = surface.getBoundingClientRect();
        const x = (event.clientX - bounds.left) / bounds.width - 0.5;
        const y = (event.clientY - bounds.top) / bounds.height - 0.5;
        surface.style.setProperty("--tilt-x", `${(x * 4).toFixed(2)}deg`);
        surface.style.setProperty("--tilt-y", `${(-y * 4).toFixed(2)}deg`);
      });
      surface.addEventListener("pointerleave", () => {
        surface.style.setProperty("--tilt-x", "0deg");
        surface.style.setProperty("--tilt-y", "0deg");
      });
    });
  }

  if (!reduceMotion) {
    document.querySelectorAll("[data-magnetic]").forEach((button) => {
      button.addEventListener("pointermove", (event) => {
        const bounds = button.getBoundingClientRect();
        const x = (event.clientX - bounds.left - bounds.width / 2) * 0.13;
        const y = (event.clientY - bounds.top - bounds.height / 2) * 0.13;
        button.style.transform = `translate3d(${Math.max(-9, Math.min(9, x))}px, ${Math.max(-9, Math.min(9, y))}px, 0)`;
      });
      button.addEventListener("pointerleave", () => {
        button.style.removeProperty("transform");
      });
    });
  }

  const contactForm = document.querySelector("#contactForm");
  const formStatus = document.querySelector("#formStatus");
  contactForm.addEventListener("submit", (event) => {
    event.preventDefault();
    contactForm.classList.add("was-validated");

    if (!contactForm.checkValidity()) {
      formStatus.textContent = "Please check the highlighted fields and try again.";
      formStatus.className = "form-status is-error";
      contactForm.querySelector(":invalid")?.focus();
      return;
    }

    formStatus.textContent = "Thanks — the form is valid. This prototype does not transmit messages.";
    formStatus.className = "form-status is-success";
    contactForm.reset();
    contactForm.classList.remove("was-validated");
  });

  document.querySelectorAll("[data-summon]").forEach((link) => {
    link.addEventListener("click", () => {
      const node = document.querySelector(`.universe-node[data-sector="${link.dataset.summon}"]`);
      if (!node) return;
      document.querySelectorAll(".universe-node.is-summoned").forEach((item) => item.classList.remove("is-summoned"));
      window.setTimeout(() => {
        node.classList.add("is-summoned");
        window.setTimeout(() => node.classList.remove("is-summoned"), 1800);
      }, reduceMotion ? 0 : 650);
    });
  });

  document.querySelectorAll(".business-card").forEach((card) => {
    card.addEventListener("pointermove", (event) => {
      const bounds = card.getBoundingClientRect();
      card.style.setProperty("--spot-x", `${((event.clientX - bounds.left) / bounds.width) * 100}%`);
      card.style.setProperty("--spot-y", `${((event.clientY - bounds.top) / bounds.height) * 100}%`);
    });
  });

  const studioLines = {
    "mobility|trust": "A journey people return to, because it keeps its word.",
    "mobility|innovation": "The next road is drawn by a question, not a habit.",
    "mobility|excellence": "Every kilometre is a chance to get the details right.",
    "mobility|progress": "Movement with people at the centre, and the horizon still open.",
    "finance|trust": "A plan feels possible when it is clear, steady and kept.",
    "finance|innovation": "New tools for familiar ambitions — saving, growing, beginning.",
    "finance|excellence": "Precision in the small print. Calm in the big decisions.",
    "finance|progress": "A step forward that still leaves room to choose.",
    "living|trust": "The things we live with should feel familiar on day one and day one thousand.",
    "living|innovation": "Everyday rooms, seen from a slightly braver angle.",
    "living|excellence": "Light, air and quiet — considered until they feel effortless.",
    "living|progress": "Homes that make tomorrow a little easier than today.",
    "care|trust": "Rituals last when they are gentle, honest and repeatable.",
    "care|innovation": "A familiar ritual, refreshed without losing its meaning.",
    "care|excellence": "Care is a craft: small, daily and exact.",
    "care|progress": "Looking after people is how a name moves forward."
  };
  const studioLine = document.querySelector("#studioLine");
  const studioKicker = document.querySelector("#studioKicker");
  const studioChips = Array.from(document.querySelectorAll(".studio-chip"));
  const studioSelection = { world: "mobility", principle: "trust" };

  const writeStudioLine = () => {
    const key = `${studioSelection.world}|${studioSelection.principle}`;
    studioKicker.textContent = `${studioSelection.world} × ${studioSelection.principle}`.toUpperCase();
    studioLine.textContent = studioLines[key];
    studioLine.classList.remove("is-writing");
    void studioLine.offsetWidth;
    studioLine.classList.add("is-writing");
  };

  const selectStudioChip = (chip) => {
    studioChips
      .filter((item) => item.dataset.studio === chip.dataset.studio)
      .forEach((item) => {
        const selected = item === chip;
        item.classList.toggle("is-selected", selected);
        item.setAttribute("aria-pressed", String(selected));
      });
    studioSelection[chip.dataset.studio] = chip.dataset.value;
    writeStudioLine();
  };

  studioChips.forEach((chip) => {
    chip.addEventListener("click", () => selectStudioChip(chip));
  });
  document.querySelector("#studioShuffle").addEventListener("click", () => {
    ["world", "principle"].forEach((group) => {
      const options = studioChips.filter((chip) => chip.dataset.studio === group);
      selectStudioChip(options[Math.floor(Math.random() * options.length)]);
    });
  });

  const studioClock = document.querySelector("#studioClock");
  const paintStudioClock = () => {
    studioClock.textContent = new Intl.DateTimeFormat("en-IN", {
      hour: "2-digit",
      minute: "2-digit"
    }).format(new Date());
  };
  paintStudioClock();
  window.setInterval(paintStudioClock, 30000);

  const compassLinks = Array.from(document.querySelectorAll(".chapter-compass a"));
  const compassSections = compassLinks
    .map((link) => document.querySelector(link.getAttribute("href")))
    .filter(Boolean);
  const setCurrentChapter = (id) => {
    compassLinks.forEach((link) => {
      const current = link.getAttribute("href") === `#${id}`;
      link.classList.toggle("is-current", current);
      if (current) link.setAttribute("aria-current", "true");
      else link.removeAttribute("aria-current");
    });
  };
  if ("IntersectionObserver" in window) {
    const compassObserver = new IntersectionObserver((entries) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) setCurrentChapter(entry.target.id);
      });
    }, { rootMargin: "-42% 0px -48% 0px", threshold: 0 });
    compassSections.forEach((section) => compassObserver.observe(section));
  }
  setCurrentChapter("home");

  const cursorAura = document.querySelector("#cursorAura");
  if (cursorAura && !reduceMotion && window.matchMedia("(hover: hover) and (pointer: fine)").matches) {
    document.body.classList.add("has-cursor");
    window.addEventListener("pointermove", (event) => {
      cursorAura.style.transform = `translate3d(${event.clientX - 18}px, ${event.clientY - 18}px, 0)`;
      cursorAura.classList.toggle("is-hot", Boolean(event.target.closest("a, button")));
    }, { passive: true });
  }

  const stageProducts = [
    { id: "pulsar", theme: "pulsar", kicker: "01 · Bajaj Auto", title: "Built for the open road.", text: "Pulsar is Bajaj Auto’s motorcycle family. Colours, models and specifications stay on the official site — this card only brings the idea closer.", cta: "Explore Pulsar", href: "https://www.bajajauto.com/" },
    { id: "chetak", theme: "chetak", kicker: "02 · Chetak", title: "Electric, with a quieter pulse.", text: "Chetak is Bajaj Auto’s electric scooter. The latest range, range figures and colours are published on the official Chetak site.", cta: "Visit Chetak", href: "https://www.chetak.com/" },
    { id: "freedom", theme: "freedom", kicker: "03 · Bajaj Auto", title: "A new fuel. The same forward motion.", text: "Freedom is Bajaj Auto’s CNG motorcycle line. Confirm the current models on the official Bajaj Auto website.", cta: "Explore Freedom", href: "https://www.bajajauto.com/" },
    { id: "fan", theme: "fan", kicker: "04 · Bajaj Electricals", title: "Air, designed for the room.", text: "Ceiling fans sit inside the home range Bajaj Electricals publishes — beside coolers, lights and other everyday products.", cta: "Browse living", href: "https://www.bajajelectricals.com/" },
    { id: "finserv", theme: "finserv", kicker: "05 · Bajaj Finserv", title: "Power your plans with clearer finance.", text: "Loans, insurance and investments are published on the official Bajaj Finserv website. This panel is a design study, not an offer.", cta: "Visit Finserv", href: "https://www.bajajfinserv.in/" },
    { id: "almond", theme: "almond", kicker: "06 · Consumer Care", title: "A ritual, held in the light.", text: "Almond Drops is a hair-oil brand from Bajaj Consumer Care. Product details belong on the company’s own site.", cta: "Visit Consumer Care", href: "https://www.bajajconsumercare.com/" }
  ];
  const stageCard = document.querySelector("#stagePanel");
  const stageTabs = Array.from(document.querySelectorAll(".stage-tab"));
  const stageKicker = document.querySelector("#stageKicker");
  const stageTitle = document.querySelector("#stageTitle");
  const stageText = document.querySelector("#stageText");
  const stageCta = document.querySelector("#stageCta");
  const stageCtaLabel = document.querySelector("#stageCtaLabel");
  const stageLens = document.querySelector("#stageLens");
  const stageVisual = document.querySelector("#stageVisual");
  const stageProgress = document.querySelector("#stageProgress");
  const stagePause = document.querySelector("#stagePause");
  const stageIsland = document.querySelector("#stage");
  let stageIndex = 0;
  let stageSettleTimer = 0;
  let stagePaused = false;
  let stageInView = false;

  const restartStageProgress = () => {
    stageProgress.classList.remove("is-running", "is-paused");
    if (reduceMotion || stagePaused || !stageInView) return;
    void stageProgress.offsetWidth;
    stageProgress.classList.add("is-running");
  };

  const showStage = (nextIndex) => {
    const next = (nextIndex + stageProducts.length) % stageProducts.length;
    const product = stageProducts[next];
    const currentScene = stageVisual.querySelector(".stage-scene.is-current");
    const upcoming = stageVisual.querySelector(`[data-scene="${product.id}"]`);
    stageCard.dataset.theme = product.theme;
    stageCard.classList.add("is-swapping");

    if (currentScene && currentScene !== upcoming) {
      currentScene.classList.remove("is-current", "is-settled");
      currentScene.classList.add("is-leaving");
      const leaving = currentScene;
      window.setTimeout(() => leaving.classList.remove("is-leaving"), reduceMotion ? 0 : 860);
    }
    upcoming.classList.remove("is-leaving");
    upcoming.classList.add("is-current");
    window.clearTimeout(stageSettleTimer);
    stageSettleTimer = window.setTimeout(() => upcoming.classList.add("is-settled"), reduceMotion ? 0 : 720);

    window.setTimeout(() => {
      stageKicker.textContent = product.kicker;
      stageTitle.textContent = product.title;
      stageText.textContent = product.text;
      stageCtaLabel.textContent = product.cta;
      stageCta.href = product.href;
      stageCard.classList.remove("is-swapping");
    }, reduceMotion ? 0 : 240);

    stageTabs.forEach((tab, tabIndex) => {
      const selected = tabIndex === next;
      tab.classList.toggle("is-active", selected);
      tab.setAttribute("aria-selected", String(selected));
      tab.tabIndex = selected ? 0 : -1;
    });
    stageCard.setAttribute("aria-labelledby", stageTabs[next].id);
    if (stageTabs[next].scrollIntoView) {
      stageTabs[next].scrollIntoView({ block: "nearest", inline: "nearest" });
    }
    stageIndex = next;
    restartStageProgress();
  };

  stageTabs.forEach((tab) => {
    tab.addEventListener("click", () => showStage(Number(tab.dataset.stage)));
  });
  document.querySelector("#stageTabs").addEventListener("keydown", (event) => {
    const current = stageTabs.indexOf(document.activeElement);
    if (current < 0) return;
    let next = current;
    if (event.key === "ArrowRight") next = (current + 1) % stageTabs.length;
    else if (event.key === "ArrowLeft") next = (current - 1 + stageTabs.length) % stageTabs.length;
    else if (event.key === "Home") next = 0;
    else if (event.key === "End") next = stageTabs.length - 1;
    else return;
    event.preventDefault();
    showStage(next);
    stageTabs[next].focus();
  });
  document.querySelector("#stagePrev").addEventListener("click", () => showStage(stageIndex - 1));
  document.querySelector("#stageNext").addEventListener("click", () => showStage(stageIndex + 1));
  stagePause.addEventListener("click", () => {
    stagePaused = !stagePaused;
    stagePause.setAttribute("aria-pressed", String(stagePaused));
    stagePause.textContent = stagePaused ? "Play" : "Pause";
    stageProgress.classList.toggle("is-paused", stagePaused);
    if (!stagePaused) restartStageProgress();
  });
  stageProgress.addEventListener("animationend", (event) => {
    if (event.target !== stageProgress || stagePaused || !stageInView || reduceMotion) return;
    showStage(stageIndex + 1);
  });
  if ("IntersectionObserver" in window) {
    const stageObserver = new IntersectionObserver((entries) => {
      stageInView = entries.some((entry) => entry.isIntersecting);
      if (stageInView && !stagePaused) restartStageProgress();
      else stageProgress.classList.add("is-paused");
    }, { threshold: 0.4 });
    stageObserver.observe(stageIsland);
  } else {
    stageInView = true;
    restartStageProgress();
  }
  if (!reduceMotion && window.matchMedia("(hover: hover) and (pointer: fine)").matches) {
    stageVisual.addEventListener("pointermove", (event) => {
      const bounds = stageVisual.getBoundingClientRect();
      const x = (event.clientX - bounds.left) / bounds.width - 0.5;
      const y = (event.clientY - bounds.top) / bounds.height - 0.5;
      stageLens.style.setProperty("--pan-x", `${(x * -16).toFixed(1)}px`);
      stageLens.style.setProperty("--pan-y", `${(y * -12).toFixed(1)}px`);
      stageLens.style.setProperty("--pan-scale", "1.035");
    });
    stageVisual.addEventListener("pointerleave", () => {
      stageLens.style.setProperty("--pan-x", "0px");
      stageLens.style.setProperty("--pan-y", "0px");
      stageLens.style.setProperty("--pan-scale", "1");
    });
  }

  const backToTop = document.querySelector("#backToTop");
  const toggleBackToTop = () => {
    backToTop.classList.toggle("is-visible", window.scrollY > 600);
  };
  window.addEventListener("scroll", toggleBackToTop, { passive: true });
  backToTop.addEventListener("click", () => {
    window.scrollTo({ top: 0, behavior: window.matchMedia("(prefers-reduced-motion: reduce)").matches ? "auto" : "smooth" });
  });
})();
