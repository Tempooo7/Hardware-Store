// Presentation Navigation Script
let currentSlide = 1;
const totalSlides = 13;

// Get elements
const slides = document.querySelectorAll('.slide');
const prevBtn = document.getElementById('prevBtn');
const nextBtn = document.getElementById('nextBtn');
const slideCounter = document.getElementById('slideCounter');
const progressFill = document.getElementById('progressFill');

// Initialize
updateSlideDisplay();

// Event Listeners
prevBtn.addEventListener('click', () => navigateSlide(-1));
nextBtn.addEventListener('click', () => navigateSlide(1));

// Keyboard navigation
document.addEventListener('keydown', (e) => {
    if (e.key === 'ArrowLeft') {
        navigateSlide(-1);
    } else if (e.key === 'ArrowRight' || e.key === ' ') {
        e.preventDefault();
        navigateSlide(1);
    } else if (e.key === 'Home') {
        goToSlide(1);
    } else if (e.key === 'End') {
        goToSlide(totalSlides);
    }
});

// Touch/Swipe support
let touchStartX = 0;
let touchEndX = 0;

document.addEventListener('touchstart', (e) => {
    touchStartX = e.changedTouches[0].screenX;
});

document.addEventListener('touchend', (e) => {
    touchEndX = e.changedTouches[0].screenX;
    handleSwipe();
});

function handleSwipe() {
    const swipeThreshold = 50;
    const diff = touchStartX - touchEndX;
    
    if (Math.abs(diff) > swipeThreshold) {
        if (diff > 0) {
            // Swipe left - next slide
            navigateSlide(1);
        } else {
            // Swipe right - previous slide
            navigateSlide(-1);
        }
    }
}

// Navigation function
function navigateSlide(direction) {
    const newSlide = currentSlide + direction;
    
    if (newSlide >= 1 && newSlide <= totalSlides) {
        goToSlide(newSlide);
    }
}

// Go to specific slide
function goToSlide(slideNumber) {
    // Remove active class from current slide
    slides[currentSlide - 1].classList.remove('active');
    
    // Add prev class for animation
    if (slideNumber < currentSlide) {
        slides[currentSlide - 1].classList.add('prev');
        setTimeout(() => {
            slides[currentSlide - 1].classList.remove('prev');
        }, 600);
    }
    
    // Update current slide
    currentSlide = slideNumber;
    
    // Add active class to new slide
    slides[currentSlide - 1].classList.add('active');
    
    // Update display
    updateSlideDisplay();
}

// Update slide counter and progress bar
function updateSlideDisplay() {
    slideCounter.textContent = `${currentSlide} / ${totalSlides}`;
    
    // Update progress bar
    const progress = (currentSlide / totalSlides) * 100;
    progressFill.style.width = `${progress}%`;
    
    // Update button states
    prevBtn.disabled = currentSlide === 1;
    nextBtn.disabled = currentSlide === totalSlides;
    
    // Update button opacity
    prevBtn.style.opacity = currentSlide === 1 ? '0.5' : '1';
    nextBtn.style.opacity = currentSlide === totalSlides ? '0.5' : '1';
    prevBtn.style.cursor = currentSlide === 1 ? 'not-allowed' : 'pointer';
    nextBtn.style.cursor = currentSlide === totalSlides ? 'not-allowed' : 'pointer';
}

// Fullscreen toggle (optional - press F key)
document.addEventListener('keydown', (e) => {
    if (e.key === 'f' || e.key === 'F') {
        toggleFullscreen();
    }
});

function toggleFullscreen() {
    if (!document.fullscreenElement) {
        document.documentElement.requestFullscreen().catch(err => {
            console.log(`Error attempting to enable fullscreen: ${err.message}`);
        });
    } else {
        if (document.exitFullscreen) {
            document.exitFullscreen();
        }
    }
}

// Add animation to elements when slide becomes active
const observerOptions = {
    threshold: 0.5
};

const observer = new IntersectionObserver((entries) => {
    entries.forEach(entry => {
        if (entry.isIntersecting) {
            entry.target.style.animation = 'fadeInUp 0.6s ease-out';
        }
    });
}, observerOptions);

// Observe all slides
slides.forEach(slide => {
    observer.observe(slide);
});

// Add CSS animation
const style = document.createElement('style');
style.textContent = `
    @keyframes fadeInUp {
        from {
            opacity: 0;
            transform: translateY(30px);
        }
        to {
            opacity: 1;
            transform: translateY(0);
        }
    }
`;
document.head.appendChild(style);

// Print functionality (optional - press P key)
document.addEventListener('keydown', (e) => {
    if (e.key === 'p' || e.key === 'P') {
        e.preventDefault();
        window.print();
    }
});

// Help overlay (optional - press H key)
document.addEventListener('keydown', (e) => {
    if (e.key === 'h' || e.key === 'H') {
        showHelp();
    }
});

function showHelp() {
    const helpText = `
Keyboard Shortcuts:
→ or Space: Next slide
← : Previous slide
Home: First slide
End: Last slide
F: Toggle fullscreen
P: Print presentation
H: Show this help
    `;
    alert(helpText);
}

console.log('Zigbee Presentation loaded successfully!');
console.log('Keyboard shortcuts: Arrow keys, Space, Home, End, F (fullscreen), P (print), H (help)');
