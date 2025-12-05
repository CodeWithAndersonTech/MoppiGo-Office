// Floating Squares Background Animation
(function() {
    'use strict';

    const colors = {
        primary: '#FF7A00'
    };

    let squaresContainer = null;
    let animationFrames = [];
    let isRunning = false;

    function rand(min, max) {
        return Math.random() * (max - min) + min;
    }

    function getViewportDimensions() {
        return {
            width: Math.max(window.innerWidth, document.documentElement.clientWidth),
            height: Math.max(window.innerHeight, document.documentElement.clientHeight)
        };
    }

    function createFloatingSquares(options = {}) {
        const {
            count = 12,
            minSize = 8,
            maxSize = 32
        } = options;

        // Eğer zaten varsa temizle
        if (squaresContainer) {
            stopAnimations();
            squaresContainer.remove();
        }

        const viewport = getViewportDimensions();
        const width = viewport.width;
        const height = viewport.height;

        // Container oluştur
        squaresContainer = document.createElement('div');
        squaresContainer.className = 'floating-squares-container';
        squaresContainer.style.cssText = `
            position: fixed;
            top: 0;
            left: 0;
            width: 100vw;
            height: 100vh;
            pointer-events: none;
            z-index: 0;
            overflow: hidden;
        `;

        // Karelerin özelliklerini oluştur - tüm ekrana yayılacak şekilde
        const specs = Array.from({ length: count }).map(() => {
            const size = rand(minSize, maxSize);
            // Tüm genişlik boyunca eşit dağılım için daha geniş aralık
            // Ekranın dışından başlayıp içine girecek şekilde
            const startX = rand(-size * 2, width + size * 2);
            const driftX = rand(-80, 80);
            const duration = rand(12000, 20000);
            const delay = rand(0, 5000);
            const rotate = rand(-15, 15);
            const opacity = rand(0.05, 0.15);

            return { size, startX, driftX, duration, delay, rotate, opacity };
        });

        // Her kare için element oluştur
        specs.forEach((spec) => {
            const square = document.createElement('div');
            square.className = 'floating-square';
            square.style.cssText = `
                position: absolute;
                width: ${spec.size}px;
                height: ${spec.size}px;
                background-color: ${colors.primary};
                border-radius: 8px;
                opacity: ${spec.opacity};
                will-change: transform;
            `;

            const startY = height + spec.size;
            const endY = -spec.size;
            let startTime = null;
            let isActive = false;
            const delayMs = spec.delay;

            const animate = (currentTime) => {
                if (!isRunning) return;

                if (!isActive) {
                    if (!startTime) {
                        startTime = currentTime;
                    }
                    if (currentTime - startTime < delayMs) {
                        animationFrames.push(requestAnimationFrame(animate));
                        return;
                    }
                    isActive = true;
                    startTime = currentTime;
                }

                const elapsed = (currentTime - startTime) % spec.duration;
                const progress = elapsed / spec.duration;
                
                // Y pozisyonu (yukarı doğru)
                const currentY = startY - (startY - endY) * progress;
                
                // X drift (sinüs dalgası) - daha geniş hareket
                const driftAmount = Math.sin(progress * Math.PI * 2) * spec.driftX;
                const currentX = spec.startX + driftAmount;

                square.style.transform = `translate3d(${currentX}px, ${currentY}px, 0) rotate(${spec.rotate}deg)`;
                
                animationFrames.push(requestAnimationFrame(animate));
            };

            animationFrames.push(requestAnimationFrame(animate));
            squaresContainer.appendChild(square);
        });

        // Container'ı body'ye ekle
        document.body.appendChild(squaresContainer);
        isRunning = true;

        // Sayfa içeriğini z-index ile öne al
        if (!document.getElementById('floating-squares-style')) {
            const style = document.createElement('style');
            style.id = 'floating-squares-style';
            style.textContent = `
                .login-container, .register-container, .container, .form-card,
                .header, .main-wrapper, .register-container,
                .page-header, .categories-grid, .services-grid, .services-table,
                .action-bar, .empty-state {
                    position: relative;
                    z-index: 1;
                }
                .moppigo-brand {
                    position: fixed !important;
                    z-index: 100 !important;
                }
                .floating-squares-container {
                    position: fixed !important;
                    top: 0 !important;
                    left: 0 !important;
                    width: 100vw !important;
                    height: 100vh !important;
                    z-index: 0 !important;
                }
            `;
            document.head.appendChild(style);
        }
    }

    function stopAnimations() {
        isRunning = false;
        animationFrames.forEach(cancelAnimationFrame);
        animationFrames = [];
    }

    // Sayfa yüklendiğinde başlat
    function init() {
        createFloatingSquares();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }

    // Window resize'da yeniden oluştur
    let resizeTimeout;
    window.addEventListener('resize', () => {
        clearTimeout(resizeTimeout);
        resizeTimeout = setTimeout(() => {
            stopAnimations();
            createFloatingSquares();
        }, 300);
    });

    // Orientation change'de yeniden oluştur (mobil için)
    window.addEventListener('orientationchange', () => {
        setTimeout(() => {
            stopAnimations();
            createFloatingSquares();
        }, 500);
    });
})();
