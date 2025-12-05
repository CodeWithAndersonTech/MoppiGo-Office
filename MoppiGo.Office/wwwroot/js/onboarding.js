// Onboarding System
(function() {
    'use strict';

    // Help icon button
    const helpIcon = document.getElementById('helpIcon');
    const onboardingModal = document.getElementById('onboardingModal');
    const onboardingOverlay = document.getElementById('onboardingOverlay');
    const onboardingClose = document.getElementById('onboardingClose');
    const onboardingContent = document.getElementById('onboardingContent');

    if (!helpIcon || !onboardingModal) return;

    // Open modal
    helpIcon.addEventListener('click', function(e) {
        e.preventDefault();
        e.stopPropagation();
        onboardingModal.style.display = 'flex';
        onboardingOverlay.style.display = 'block';
        document.body.style.overflow = 'hidden';
    });

    // Close modal
    function closeModal() {
        onboardingModal.style.display = 'none';
        onboardingOverlay.style.display = 'none';
        document.body.style.overflow = '';
    }

    if (onboardingClose) {
        onboardingClose.addEventListener('click', closeModal);
    }

    if (onboardingOverlay) {
        onboardingOverlay.addEventListener('click', closeModal);
    }

    // Close on Escape key
    document.addEventListener('keydown', function(e) {
        if (e.key === 'Escape' && onboardingModal.style.display === 'flex') {
            closeModal();
        }
    });
})();

