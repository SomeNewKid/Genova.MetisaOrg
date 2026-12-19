/* === Theme Image Swap (unhides when swaps are ready) =================== */
(function () {
    const PICTURE_SELECTOR = 'picture[data-theme-swap]';
    const d = document;
    const html = d.documentElement;

    // OS preference watcher
    const mql = window.matchMedia ? window.matchMedia('(prefers-color-scheme: dark)') : null;
    const systemPrefersDark = () => !!(mql && mql.matches);

    // First URL from a srcset string
    const firstFromSrcset = (srcset) => {
        if (!srcset) return null;
        const first = srcset.split(',')[0].trim();
        const url = first.split(/\s+/)[0];
        return url || null;
    };

    // Remove the prehide class as soon as all pending swaps/decodes complete
    function unhideIfDone(pending) {
        if (pending.count === 0 && html.classList.contains('theme-prehide')) {
            html.classList.remove('theme-prehide');
        }
    }

    // Swap helper: set src and wait until pixels are ready (decode/load), then finalize
    function setImgSrcAndWait(img, targetURL, pending) {
        if (!targetURL) return;
        pending.count++;

        const finalize = () => { pending.count--; unhideIfDone(pending); };

        // Ensure absolute equality checks don’t block us unnecessarily
        const resolvedTarget = new URL(targetURL, d.baseURI).href;
        const resolvedCurrent = new URL(img.currentSrc || img.src, d.baseURI).href;

        // Assign even if same URL, to trigger decode path consistently if needed
        if (resolvedCurrent !== resolvedTarget) {
            img.src = targetURL;
        }

        // Wait until pixels are ready
        if (typeof img.decode === 'function') {
            img.decode().catch(() => { }).finally(finalize);
        } else if (img.complete && img.naturalWidth > 0) {
            finalize();
        } else {
            img.addEventListener('load', finalize, { once: true });
            img.addEventListener('error', finalize, { once: true });
        }
    }

    function disableDarkSources(pic) {
        const darkSources = pic.querySelectorAll('source[media*="(prefers-color-scheme: dark)"]');
        darkSources.forEach((src) => {
            if (src.dataset.origMedia == null) {
                src.dataset.origMedia = src.getAttribute('media') || '';
            }
            if (src.getAttribute('media') !== 'not all') {
                src.setAttribute('media', 'not all'); // never matches
            }
        });
    }

    function restoreDarkSources(pic) {
        const modified = pic.querySelectorAll('source[data-orig-media]');
        modified.forEach((src) => {
            src.setAttribute('media', src.dataset.origMedia);
            delete src.dataset.origMedia;
        });
    }

    function applyOverridesForTheme(theme) {
        const mismatchDark = theme === 'dark' && !systemPrefersDark(); // Force dark
        const mismatchLight = theme === 'light' && systemPrefersDark(); // Force light

        const pics = d.querySelectorAll(PICTURE_SELECTOR);
        const pending = { count: 0 };

        pics.forEach((pic) => {
            const img = pic.querySelector('img');
            if (!img) return;

            // Remember original (light) src once.
            if (!img.dataset.lightSrc) {
                const current = img.getAttribute('src') || '';
                if (current) img.dataset.lightSrc = current;
            }

            const darkSource = pic.querySelector('source[media*="(prefers-color-scheme: dark)"]');
            const darkURL = darkSource ? firstFromSrcset(darkSource.getAttribute('srcset')) : null;

            if (mismatchDark) {
                // System light, site dark -> force dark via <img src>, ensure dark sources restored
                restoreDarkSources(pic);
                if (darkURL) setImgSrcAndWait(img, darkURL, pending);

            } else if (mismatchLight) {
                // System dark, site light -> force light by disabling dark sources and restoring <img>
                disableDarkSources(pic);
                const lightURL = img.dataset.lightSrc;
                if (lightURL) setImgSrcAndWait(img, lightURL, pending);

            } else {
                // Themes match OS -> restore baseline and let browser choose naturally
                restoreDarkSources(pic);

                // If OS is light, ensure <img> shows original light fallback explicitly
                if (!systemPrefersDark()) {
                    const lightURL = img.dataset.lightSrc;
                    if (lightURL) setImgSrcAndWait(img, lightURL, pending);
                }
                // If OS is dark, restored sources will naturally prefer the dark <source>.
            }
        });

        // If nothing queued, unhide immediately (head script is still a fallback)
        unhideIfDone(pending);
    }

    // Run once on DOM ready
    const runInitial = () => {
        const theme = d.documentElement.dataset.theme ||
            (systemPrefersDark() ? 'dark' : 'light');
        applyOverridesForTheme(theme);
    };
    if (d.readyState === 'loading') {
        d.addEventListener('DOMContentLoaded', runInitial, { once: true });
    } else {
        runInitial();
    }

    // React to theme changes immediately (no delay for user clicks)
    const mo = new MutationObserver((records) => {
        for (const r of records) {
            if (r.type === 'attributes' && r.attributeName === 'data-theme') {
                applyOverridesForTheme(d.documentElement.dataset.theme || '');
                break;
            }
        }
    });
    mo.observe(d.documentElement, { attributes: true });

    // React to live OS theme changes
    if (mql) {
        const handler = () => applyOverridesForTheme(d.documentElement.dataset.theme || '');
        if (mql.addEventListener) mql.addEventListener('change', handler);
        else if (mql.addListener) mql.addListener(handler); // legacy Safari
    }
})();
