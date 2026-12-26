// Движението на началната страница. Библиотеки: GSAP + ScrollTrigger (анимации при скрол) и Lenis (плавен скрол).
(function () {
    const wantsMotion = matchMedia('(prefers-reduced-motion: no-preference)').matches;

    initCalculator();
    initFlipComb();
    if (!wantsMotion) return;

    gsap.registerPlugin(ScrollTrigger);
    document.documentElement.classList.add('has-motion');
    initSmoothScroll();
    initMeadow();
    initStream();
    addDots('.night__stars', 60, 2, 4, [2, 6]);
    addDots('.night__flies', 16, 5, 8, [5, 11]);

    function initSmoothScroll() {
        const lenis = new Lenis({ duration: 1.1 });
        lenis.on('scroll', ScrollTrigger.update);
        gsap.ticker.add((time) => lenis.raf(time * 1000));
        gsap.ticker.lagSmoothing(0);

        document.querySelector('.meadow__actions a').addEventListener('click', (e) => {
            e.preventDefault();
            lenis.scrollTo('#extractor');
        });
    }

    // Сцената стои на място, докато шестоъгълникът от входа на кошера изпълни екрана.
    function initMeadow() {
        const inside = document.querySelector('.inside');
        const scene = document.querySelector('.meadow__scene');

        // Буквите падат една след друга при зареждане.
        gsap.from('.meadow__text h1 span', { y: -90, rotate: () => gsap.utils.random(-14, 14), opacity: 0, duration: .8, stagger: .05, ease: 'back.out(1.6)' });
        gsap.from('.meadow__text p, .meadow__actions', { y: 24, opacity: 0, duration: .7, delay: .55, stagger: .12 });

        // Къде точно на екрана е входът на кошера.
        const entrance = () => {
            const hive = document.getElementById('hero-hive');
            return { x: hive.offsetLeft + hive.offsetWidth / 2, y: hive.offsetTop + hive.offsetHeight * .77 };
        };
        const placeEntrance = () => {
            const { x, y } = entrance();
            inside.style.setProperty('--x', x + 'px');
            inside.style.setProperty('--y', y + 'px');
            scene.style.transformOrigin = `${x}px ${y}px`;
        };
        placeEntrance();
        ScrollTrigger.addEventListener('refreshInit', placeEntrance);

        // Радиус, при който шестоъгълникът покрива и най-далечния ъгъл.
        const fullRadius = () => Math.hypot(innerWidth / 2, entrance().y) * 1.17;

        const timeline = gsap.timeline({
            defaults: { ease: 'none' },
            scrollTrigger: { trigger: '.meadow', pin: true, start: 'top top', end: '+=150%', scrub: 1, invalidateOnRefresh: true }
        });
        timeline
            .to(scene, { scale: 2.4, duration: 1, ease: 'power1.in' }, 0)
            .to('.meadow__text', { yPercent: -60, autoAlpha: 0, duration: .4 }, 0)
            .fromTo(inside, { '--r': '0px' }, { '--r': () => fullRadius() + 'px', duration: .75, ease: 'power2.in' }, .25)
            .from('.inside h2', { scale: .55, autoAlpha: 0, duration: .35 }, .7)
            .to({}, { duration: .25 });

        document.querySelectorAll('.meadow__scene .layer').forEach((layer) => {
            timeline.to(layer, { yPercent: (1 - layer.dataset.depth) * -6, duration: 1 }, 0);
        });

        // Слоевете следват мишката: близките повече, далечните по-малко.
        if (!matchMedia('(hover: hover) and (pointer: fine)').matches) return;
        const movers = [...document.querySelectorAll('.meadow__scene .layer')].map((layer) => ({
            depth: Number(layer.dataset.depth),
            move: gsap.quickTo(layer, 'x', { duration: .9, ease: 'power3' })
        }));
        // Кошерът стои на поляната, затова се движи заедно с нея.
        movers.push({ depth: 1, move: gsap.quickTo('#hero-hive', 'x', { duration: .9, ease: 'power3' }) });
        document.querySelector('.meadow').addEventListener('pointermove', (e) => {
            const offset = e.clientX / innerWidth - .5;
            movers.forEach(({ depth, move }) => move(-offset * depth * 46));
        });
    }

    // Медът се стича надолу, докато се скролва, а пчелите изскачат от прозорците си.
    function initStream() {
        gsap.from('.stream__honey', { scaleY: 0, ease: 'none', scrollTrigger: { trigger: '.stream__body', start: 'top 70%', end: 'bottom 75%', scrub: 1 } });
        gsap.utils.toArray('.stream__step .portrait img').forEach((bee) => {
            gsap.from(bee, { yPercent: 45, scale: .4, rotate: -14, autoAlpha: 0, duration: .9, ease: 'back.out(1.8)', scrollTrigger: { trigger: bee.parentElement, start: 'top 78%' } });
        });
    }

    // Звезди и светулки на случайни места и със случаен ритъм.
    function addDots(selector, count, minSize, maxSize, duration) {
        const random = gsap.utils.random;
        document.querySelector(selector).innerHTML = Array.from({ length: count }, () =>
            `<i style="--x:${random(1, 99)}%;--y:${random(2, 80)}%;--s:${random(minSize, maxSize)}px;--d:${random(...duration)}s;--delay:-${random(0, 9)}s;--dx:${random(-70, 70)}px"></i>`).join('');
    }

    // ===== Калкулаторът: сумата идва от сървъра, тук само се показва =====
    function initCalculator() {
        const form = document.getElementById('calculator');
        const art = document.querySelector('.extractor__art');
        const jar = art.querySelector('.jar');
        const format = new Intl.NumberFormat('bg-BG', { useGrouping: 'always' });
        let timer, lastRequest = 0;

        function showInputs() {
            form.querySelectorAll('input').forEach((input) => {
                const position = (input.value - input.min) / (input.max - input.min);
                input.style.setProperty('--fill-width', position * 100 + '%');
                form.querySelector(`output[for="${input.id}"]`).textContent = format.format(input.value);
            });
        }

        async function calculate() {
            const request = ++lastRequest;
            const response = await fetch(form.action + '?' + new URLSearchParams(new FormData(form)));
            // По-стар отговор не бива да замени по-новия.
            if (!response.ok || request !== lastRequest) return;
            const data = await response.json();

            jar.style.setProperty('--level', data.level);
            jar.querySelector('.jar__text').textContent = data.bonus;
            jar.querySelector('.jar__subtext').textContent = data.euro;
            jar.setAttribute('aria-label', `${data.bonus}, изпълнение ${data.percent}`);
            document.getElementById('calculator-bonus').textContent = data.bonus;
            document.getElementById('calculator-percent').textContent = data.percent;
            document.getElementById('calculator-message').textContent = data.message;

            art.classList.remove('is-spinning');
            void art.offsetWidth; // рестартира анимацията на центрофугата
            art.classList.add('is-spinning');
        }

        form.addEventListener('input', () => {
            showInputs();
            clearTimeout(timer);
            timer = setTimeout(calculate, 120);
        });
        form.addEventListener('submit', (e) => e.preventDefault());
        showInputs();
    }

    function initFlipComb() {
        document.querySelectorAll('.flip').forEach((cell) => cell.addEventListener('click', () => {
            cell.setAttribute('aria-pressed', cell.getAttribute('aria-pressed') !== 'true');
        }));
    }
})();
