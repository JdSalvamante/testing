$(document).ready(function () {
    var $sidebar = $('#sidebar');
    var $body = $('body');
    var $themeIcon = $('#theme-icon');
    var collapseTimeout;
    var isHovering = false;

    // ============================================
    // 1. SIDEBAR AUTO-COLLAPSE (Hover behavior)
    // ============================================
    // Desktop: Sidebar auto-collapses when mouse leaves, expands on hover
    if ($(window).width() >= 768) {
        // Sidebar starts collapsed by default
        $sidebar.addClass('collapsed');
        $('.main-content').css('margin-left', '70px');

        // On mouse enter: expand sidebar
        $sidebar.on('mouseenter', function () {
            clearTimeout(collapseTimeout);
            isHovering = true;
            if ($(window).width() >= 768) {
                $sidebar.removeClass('collapsed');
                $('.main-content').css('margin-left', '260px');
            }
        });

        // On mouse leave: collapse after delay
        $sidebar.on('mouseleave', function () {
            isHovering = false;
            if ($(window).width() >= 768) {
                collapseTimeout = setTimeout(function () {
                    if (!isHovering) {
                        $sidebar.addClass('collapsed');
                        $('.main-content').css('margin-left', '70px');
                    }
                }, 300); // 300ms delay before collapsing
            }
        });

        // Also keep expanded when mouse is over main content (connected area)
        $('.main-content').on('mouseenter', function () {
            if ($(window).width() >= 768) {
                collapseTimeout = setTimeout(function () {
                    if (!isHovering) {
                        $sidebar.addClass('collapsed');
                        $('.main-content').css('margin-left', '70px');
                    }
                }, 300);
            }
        });
    }

    // Mobile: Toggle button opens/closes sidebar
    $('#sidebar-toggle').on('click', function () {
        if ($(window).width() < 768) {
            $sidebar.toggleClass('open');
            if ($sidebar.hasClass('open')) {
                if ($('.mobile-overlay').length === 0) {
                    $('body').append('<div class="mobile-overlay"></div>');
                }
                $('.mobile-overlay').addClass('active');
            } else {
                $('.mobile-overlay').removeClass('active');
            }
        } else {
            // On desktop: toggle manually (override auto-collapse)
            $sidebar.toggleClass('collapsed');
            if ($sidebar.hasClass('collapsed')) {
                $('.main-content').css('margin-left', '70px');
            } else {
                $('.main-content').css('margin-left', '260px');
            }
        }
    });

    // Mobile overlay click
    $(document).on('click', '.mobile-overlay', function () {
        $sidebar.removeClass('open');
        $(this).removeClass('active');
    });

    // Search toggle
    $('#sidebar-search-toggle').on('click', function () {
        if ($sidebar.hasClass('collapsed')) {
            clearTimeout(collapseTimeout);
            $sidebar.removeClass('collapsed');
            $('.main-content').css('margin-left', '260px');
        }
    });

    // Window resize
    $(window).on('resize', function () {
        if ($(window).width() >= 768) {
            $sidebar.removeClass('open');
            $('.mobile-overlay').removeClass('active');
        }
    });

    // ============================================
    // 2. ACTIVE MENU HIGHLIGHTING
    // ============================================
    var currentPath = window.location.pathname;
    $('.sidebar-link').each(function () {
        var $link = $(this);
        var href = $link.attr('href') || '';
        if (href && (currentPath === href || currentPath.startsWith(href + '/'))) {
            $link.addClass('active');
        } else {
            $link.removeClass('active');
        }
    });

    // ============================================
    // 3. DARK MODE
    // ============================================
    // Check saved preference
    if (localStorage.getItem('darkMode') === 'true') {
        $body.addClass('dark-mode');
        $themeIcon.removeClass('bi-brightness-high').addClass('bi-moon-fill');
    }

    // Toggle dark mode
    $('#theme-toggle').on('click', function () {
        $body.toggleClass('dark-mode');
        var isDarkMode = $body.hasClass('dark-mode');
        localStorage.setItem('darkMode', isDarkMode);

        if (isDarkMode) {
            $themeIcon.removeClass('bi-brightness-high').addClass('bi-moon-fill');
        } else {
            $themeIcon.removeClass('bi-moon-fill').addClass('bi-brightness-high');
        }
    });

    // ============================================
    // 4. SIDEBAR TOOLTIPS (for collapsed state)
    // ============================================
    var $tooltip = $('#sidebar-tooltip');
    $('.sidebar-link').on('mouseenter', function (e) {
        if ($sidebar.hasClass('collapsed')) {
            var text = $(this).find('.sidebar-text').text();
            $tooltip.text(text).addClass('visible');
            var rect = this.getBoundingClientRect();
            $tooltip.css({
                top: rect.top + (rect.height / 2) - ($tooltip.outerHeight() / 2),
                left: rect.right + 10
            });
        }
    }).on('mouseleave', function () {
        $tooltip.removeClass('visible');
    });

    // ============================================
    // 5. MOBILE OVERLAY
    // ============================================
    if ($('.mobile-overlay').length === 0) {
        $('body').append('<div class="mobile-overlay"></div>');
    }
});
