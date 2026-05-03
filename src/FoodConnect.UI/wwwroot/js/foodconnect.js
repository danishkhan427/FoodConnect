// Smooth scroll helpers for FoodConnect (cart banner, anchors)
window.fcScroll = {
    toElementById: function (elementId) {
        var el = document.getElementById(elementId);
        if (!el) return;
        try {
            el.scrollIntoView({ behavior: 'smooth', block: 'start', inline: 'nearest' });
        } catch (e) {
            try {
                el.scrollIntoView(true);
            } catch (_) { /* ignore */ }
        }
    }
};
