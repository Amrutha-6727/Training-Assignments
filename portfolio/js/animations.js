(() => {
  const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  const revealItems = document.querySelectorAll("[data-reveal]");

  if ("IntersectionObserver" in window && !reduceMotion) {
    const revealObserver = new IntersectionObserver((entries, observer) => {
      entries.forEach((entry) => {
        if (!entry.isIntersecting) return;
        entry.target.classList.add("is-visible");
        observer.unobserve(entry.target);
      });
    }, { threshold: 0.14, rootMargin: "0px 0px -30px 0px" });

    revealItems.forEach((item) => revealObserver.observe(item));
  } else {
    revealItems.forEach((item) => item.classList.add("is-visible"));
  }

  const counters = document.querySelectorAll("[data-counter]");
  const animateCounter = (element) => {
    const target = Number(element.dataset.counter);
    if (!Number.isFinite(target)) return;
    if (reduceMotion) {
      element.textContent = String(target);
      return;
    }

    const duration = 1100;
    const start = performance.now();
    const tick = (now) => {
      const progress = Math.min((now - start) / duration, 1);
      const eased = 1 - Math.pow(1 - progress, 3);
      element.textContent = String(Math.round(target * eased));
      if (progress < 1) window.requestAnimationFrame(tick);
    };
    window.requestAnimationFrame(tick);
  };

  if ("IntersectionObserver" in window && !reduceMotion) {
    const counterObserver = new IntersectionObserver((entries, observer) => {
      entries.forEach((entry) => {
        if (!entry.isIntersecting) return;
        animateCounter(entry.target);
        observer.unobserve(entry.target);
      });
    }, { threshold: 0.65 });
    counters.forEach((counter) => counterObserver.observe(counter));
  } else {
    counters.forEach(animateCounter);
  }

  const hero = document.querySelector(".hero-section");
  const heroImage = hero?.querySelector(".hero-image");
  if (hero && heroImage && !reduceMotion && window.matchMedia("(pointer: fine)").matches) {
    hero.addEventListener("pointermove", (event) => {
      const bounds = hero.getBoundingClientRect();
      const x = (event.clientX - bounds.left) / bounds.width - 0.5;
      const y = (event.clientY - bounds.top) / bounds.height - 0.5;
      heroImage.style.setProperty("--mouse-x", `${(-x * 18).toFixed(1)}px`);
      heroImage.style.setProperty("--mouse-y", `${(-y * 14).toFixed(1)}px`);
    });
    hero.addEventListener("pointerleave", () => {
      heroImage.style.setProperty("--mouse-x", "0px");
      heroImage.style.setProperty("--mouse-y", "0px");
    });
  }

  const particleCanvas = document.querySelector("#heroParticles");
  const particleContext = particleCanvas?.getContext("2d");
  if (particleCanvas && particleContext) {
    const particles = [];
    let particleWidth = 0;
    let particleHeight = 0;
    let particleFrame = 0;
    let heroVisible = true;

    const sizeParticleCanvas = () => {
      const bounds = particleCanvas.getBoundingClientRect();
      const scale = Math.min(window.devicePixelRatio || 1, 2);
      particleWidth = bounds.width;
      particleHeight = bounds.height;
      particleCanvas.width = Math.round(particleWidth * scale);
      particleCanvas.height = Math.round(particleHeight * scale);
      particleContext.setTransform(scale, 0, 0, scale, 0, 0);
      particles.length = 0;
      for (let index = 0; index < 38; index += 1) {
        particles.push({
          x: Math.random() * particleWidth,
          y: Math.random() * particleHeight,
          radius: 0.7 + Math.random() * 1.4,
          speed: 0.08 + Math.random() * 0.24,
          phase: Math.random() * Math.PI * 2
        });
      }
    };

    const drawParticles = (time = 0) => {
      particleContext.clearRect(0, 0, particleWidth, particleHeight);
      particles.forEach((particle) => {
        if (!reduceMotion) {
          particle.y -= particle.speed;
          if (particle.y < -3) {
            particle.y = particleHeight + 3;
            particle.x = Math.random() * particleWidth;
          }
        }
        const shimmer = reduceMotion ? 0.3 : 0.16 + (Math.sin(time / 900 + particle.phase) + 1) * 0.22;
        particleContext.beginPath();
        particleContext.arc(particle.x, particle.y, particle.radius, 0, Math.PI * 2);
        particleContext.fillStyle = `rgba(157, 202, 255, ${shimmer.toFixed(2)})`;
        particleContext.shadowBlur = reduceMotion ? 0 : 10;
        particleContext.shadowColor = "rgba(98, 167, 255, 0.8)";
        particleContext.fill();
      });
      particleContext.shadowBlur = 0;
      if (!reduceMotion && heroVisible && !document.hidden) particleFrame = window.requestAnimationFrame(drawParticles);
    };

    const startParticles = () => {
      if (reduceMotion) {
        sizeParticleCanvas();
        drawParticles();
        return;
      }
      if (particleFrame) window.cancelAnimationFrame(particleFrame);
      sizeParticleCanvas();
      particleFrame = window.requestAnimationFrame(drawParticles);
    };

    if ("IntersectionObserver" in window) {
      const particleObserver = new IntersectionObserver(([entry]) => {
        heroVisible = entry.isIntersecting;
        if (heroVisible) startParticles();
        else if (particleFrame) window.cancelAnimationFrame(particleFrame);
      });
      particleObserver.observe(particleCanvas);
    } else {
      startParticles();
    }
    window.addEventListener("resize", startParticles, { passive: true });
    document.addEventListener("visibilitychange", () => {
      if (document.hidden && particleFrame) window.cancelAnimationFrame(particleFrame);
      else if (!document.hidden && heroVisible && !reduceMotion) startParticles();
    });
  }

  if (reduceMotion) return;
  const parallaxItems = document.querySelectorAll("[data-parallax]");
  const journeySection = document.querySelector(".journey-section");
  const journeyImage = document.querySelector("#journeyImage");
  let frameRequested = false;
  const updateJourneyZoom = () => {
    if (!journeySection || !journeyImage) return;
    const bounds = journeySection.getBoundingClientRect();
    const progress = Math.min(1, Math.max(0, (window.innerHeight - bounds.top) / (window.innerHeight + bounds.height)));
    journeyImage.style.setProperty("--journey-zoom", (1.04 + progress * 0.1).toFixed(3));
  };
  const updateParallax = () => {
    const viewportHeight = window.innerHeight;
    parallaxItems.forEach((item) => {
      const rect = item.getBoundingClientRect();
      if (rect.bottom < 0 || rect.top > viewportHeight) return;
      const speed = Number(item.dataset.parallax) || 0;
      const offset = (rect.top + rect.height / 2 - viewportHeight / 2) * speed;
      const horizontal = item === heroImage ? "var(--mouse-x, 0px)" : "0px";
      const vertical = item === heroImage ? "var(--mouse-y, 0px)" : "0px";
      item.style.transform = `translate3d(${horizontal}, calc(${vertical} + ${offset.toFixed(1)}px), 0)`;
    });
    updateJourneyZoom();
    frameRequested = false;
  };
  window.addEventListener("scroll", () => {
    if (frameRequested) return;
    frameRequested = true;
    window.requestAnimationFrame(updateParallax);
  }, { passive: true });
  window.addEventListener("resize", updateParallax, { passive: true });
  updateParallax();
})();
