/* ============================================================
   BADMINTON SHOP - Main JavaScript
   jQuery-based e-commerce functionality
   ============================================================ */

$(document).ready(function () {

    /* -----------------------------------------------------------
       Cart Functions
       ----------------------------------------------------------- */
    window.addToCart = function (productId, quantity) {
        quantity = quantity || 1;
        var $btn = $('[data-product-id="' + productId + '"]');
        var originalHtml = $btn.html();
        $btn.prop('disabled', true).html('<i class="fa-solid fa-spinner fa-spin"></i> Đang thêm...');

        $.ajax({
            url: '/Account/AddToCart',
            type: 'POST',
            data: {
                productId: productId,
                quantity: quantity,
                __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').first().val()
            },
            success: function (response) {
                if (response.success) {
                    updateCartBadge();
                    showToast('success', 'Đã thêm vào giỏ hàng!');
                    if ($btn.length) {
                        $btn.html('<i class="fa-solid fa-check"></i> Đã thêm');
                        setTimeout(function () {
                            $btn.html(originalHtml).prop('disabled', false);
                        }, 2000);
                    }
                    var $badge = $('#cartBadge');
                    $badge.addClass('bounce');
                    setTimeout(function () { $badge.removeClass('bounce'); }, 400);
                } else {
                    showToast('error', response.message || 'Không thể thêm vào giỏ hàng.');
                    $btn.html(originalHtml).prop('disabled', false);
                }
            },
            error: function () {
                showToast('error', 'Lỗi kết nối. Vui lòng thử lại.');
                $btn.html(originalHtml).prop('disabled', false);
            }
        });
    };

    window.removeFromCart = function (productId) {
        if (!confirm('Bạn muốn xóa sản phẩm này khỏi giỏ hàng?')) return;

        $.ajax({
            url: '/Account/RemoveFromCart',
            type: 'POST',
            data: {
                productId: productId,
                __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').first().val()
            },
            success: function (response) {
                if (response.success) {
                    updateCartBadge();
                    showToast('success', 'Đã xóa khỏi giỏ hàng.');
                    var $item = $('.cart-item[data-product-id="' + productId + '"]');
                    $item.fadeOut(300, function () {
                        $(this).remove();
                        updateCartTotals();
                        if ($('.cart-item').length === 0) {
                            location.reload();
                        }
                    });
                } else {
                    showToast('error', response.message || 'Không thể xóa.');
                }
            },
            error: function () {
                showToast('error', 'Lỗi kết nối. Vui lòng thử lại.');
            }
        });
    };

    window.updateCartItem = function (productId, quantity) {
        if (quantity < 1) return;

        $.ajax({
            url: '/Account/UpdateCartItem',
            type: 'POST',
            data: {
                productId: productId,
                quantity: quantity,
                __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').first().val()
            },
            success: function (response) {
                if (response.success) {
                    updateCartBadge();
                    var $input = $('input[data-product-id="' + productId + '"]');
                    var $subtotal = $input.closest('.cart-item').find('.cart-item-subtotal');
                    if ($subtotal.length && response.subtotal) {
                        $subtotal.text(formatCurrency(response.subtotal));
                    }
                    updateCartTotals();
                } else {
                    showToast('error', response.message || 'Không thể cập nhật.');
                }
            },
            error: function () {
                showToast('error', 'Lỗi kết nối.');
            }
        });
    };

    window.updateCartBadge = function () {
        $.ajax({
            url: '/Account/GetCartSummary',
            type: 'GET',
            success: function (response) {
                var count = response.count || 0;
                var $badge = $('#cartBadge');
                $badge.text(count);
                if (count > 0) {
                    $badge.show().addClass('pulse');
                    setTimeout(function () { $badge.removeClass('pulse'); }, 1000);
                } else {
                    $badge.hide();
                }
            },
            error: function () {
                // silently fail
            }
        });
    };

    function updateCartTotals() {
        var total = 0;
        $('.cart-item').each(function () {
            var qty = parseInt($(this).find('.quantity-control input').val()) || 1;
            var price = parseInt($(this).find('.cart-item-price').data('price')) || 0;
            total += qty * price;
        });
        $('.cart-summary-total .total-amount').text(formatCurrency(total));
    }

    function formatCurrency(amount) {
        return amount.toLocaleString('vi-VN') + '₫';
    }

    /* -----------------------------------------------------------
       Search with Debounce
       ----------------------------------------------------------- */
    var searchTimeout;

    $('#searchKeyword').on('input', function () {
        var keyword = $(this).val().trim();
        var $suggestions = $('#searchSuggestions');

        clearTimeout(searchTimeout);

        if (keyword.length < 2) {
            $suggestions.hide().empty();
            return;
        }

        searchTimeout = setTimeout(function () {
            $.ajax({
                url: '/Product/SearchSuggestions',
                type: 'GET',
                data: { keyword: keyword },
                success: function (results) {
                    if (results && results.length > 0) {
                        var html = '';
                        $.each(results, function (i, item) {
                            html += '<a href="/Product/Detail/' + item.Id + '" class="search-suggestion-item">';
                            html += '<img src="' + (item.Image || '/Content/images/no-image.png') + '" alt="" />';
                            html += '<div><div class="suggestion-name">' + item.Name + '</div>';
                            html += '<div class="suggestion-price">' + formatCurrency(item.Price) + '</div></div>';
                            html += '</a>';
                        });
                        $suggestions.html(html).show();
                    } else {
                        $suggestions.hide().empty();
                    }
                }
            });
        }, 350);
    });

    $(document).on('click', function (e) {
        if (!$(e.target).closest('.search-form').length) {
            $('#searchSuggestions').hide();
        }
    });

    /* -----------------------------------------------------------
       Product Filter (AJAX)
       ----------------------------------------------------------- */
    window.filterProducts = function () {
        var params = {};

        $('#filterForm :checked').each(function () {
            var name = $(this).attr('name');
            if (!params[name]) params[name] = [];
            params[name].push($(this).val());
        });

        var minPrice = $('#minPrice').val();
        var maxPrice = $('#maxPrice').val();
        if (minPrice) params.minPrice = minPrice;
        if (maxPrice) params.maxPrice = maxPrice;

        params.keyword = $('#filterKeyword').val();
        params.categoryId = $('#filterCategoryId').val();
        params.brandId = $('#filterBrandId').val();

        var queryString = $.param(params, true);
        var currentUrl = new URL(window.location.href);
        currentUrl.search = '?' + queryString;

        $.ajax({
            url: '/Product/FilterProducts',
            type: 'GET',
            data: params,
            beforeSend: function () {
                $('#productListContainer').addClass('loading');
                $('#productListContainer').append('<div class="spinner-overlay"><div class="spinner"></div></div>');
            },
            success: function (html) {
                $('#productListContainer').html(html);
                history.pushState(null, '', currentUrl.toString());
            },
            error: function () {
                $('#productListContainer .spinner-overlay').remove();
                showToast('error', 'Lỗi khi lọc sản phẩm.');
            },
            complete: function () {
                $('#productListContainer').removeClass('loading');
                $('#productListContainer .spinner-overlay').remove();
            }
        });
    };

    $(document).on('change', '#filterForm :checkbox, #filterForm :radio', function () {
        filterProducts();
    });

    $(document).on('click', '#applyPriceFilter', function () {
        filterProducts();
    });

    /* -----------------------------------------------------------
       Sort Products
       ----------------------------------------------------------- */
    window.sortProducts = function (sortBy) {
        var url = new URL(window.location.href);
        url.searchParams.set('sort', sortBy);
        url.searchParams.set('page', 1);
        window.location.href = url.toString();
    };

    $(document).on('change', '#sortSelect', function () {
        sortProducts($(this).val());
    });

    /* -----------------------------------------------------------
       Contact Form AJAX
       ----------------------------------------------------------- */
    $('#contactForm').on('submit', function (e) {
        e.preventDefault();
        var $form = $(this);
        var $btn = $form.find('button[type="submit"]');
        var originalText = $btn.html();

        $.ajax({
            url: $form.attr('action'),
            type: 'POST',
            data: $form.serialize(),
            beforeSend: function () {
                $btn.prop('disabled', true).html('<i class="fa-solid fa-spinner fa-spin"></i> Đang gửi...');
            },
            success: function (response) {
                if (response.success) {
                    showToast('success', 'Gửi liên hệ thành công! Chúng tôi sẽ phản hồi sớm nhất.');
                    $form[0].reset();
                } else {
                    showToast('error', response.message || 'Không thể gửi liên hệ.');
                }
            },
            error: function () {
                showToast('error', 'Lỗi kết nối. Vui lòng thử lại.');
            },
            complete: function () {
                $btn.prop('disabled', false).html(originalText);
            }
        });
    });

    /* -----------------------------------------------------------
       Review Form AJAX
       ----------------------------------------------------------- */
    $('#reviewForm').on('submit', function (e) {
        e.preventDefault();
        var $form = $(this);
        var $btn = $form.find('button[type="submit"]');
        var originalText = $btn.html();

        $.ajax({
            url: $form.attr('action'),
            type: 'POST',
            data: $form.serialize(),
            beforeSend: function () {
                $btn.prop('disabled', true).html('<i class="fa-solid fa-spinner fa-spin"></i> Đang gửi...');
            },
            success: function (response) {
                if (response.success) {
                    showToast('success', 'Đánh giá đã được gửi thành công!');
                    $form[0].reset();
                    if (response.html) {
                        $('#reviewList').prepend(response.html);
                    }
                } else {
                    showToast('error', response.message || 'Không thể gửi đánh giá.');
                }
            },
            error: function () {
                showToast('error', 'Lỗi kết nối. Vui lòng thử lại.');
            },
            complete: function () {
                $btn.prop('disabled', false).html(originalText);
            }
        });
    });

    /* -----------------------------------------------------------
       Order Status Filter
       ----------------------------------------------------------- */
    $(document).on('change', '#orderStatusFilter', function () {
        var status = $(this).val();
        var url = '/Account/OrderHistory';
        if (status) {
            url += '?status=' + encodeURIComponent(status);
        }
        window.location.href = url;
    });

    /* -----------------------------------------------------------
       Admin Delete Confirm
       ----------------------------------------------------------- */
    $(document).on('click', '.btn-delete', function (e) {
        e.preventDefault();
        var $btn = $(this);
        var name = $btn.data('name') || 'mục này';
        var url = $btn.attr('href') || $btn.data('url');

        var confirmModal = $(
            '<div class="modal fade" id="confirmDeleteModal" tabindex="-1">' +
            '<div class="modal-dialog modal-dialog-centered">' +
            '<div class="modal-content">' +
            '<div class="modal-header">' +
            '<h5 class="modal-title"><i class="fa-solid fa-triangle-exclamation text-danger me-2"></i>Xác nhận xóa</h5>' +
            '<button type="button" class="btn-close" data-bs-dismiss="modal"></button>' +
            '</div>' +
            '<div class="modal-body">' +
            '<p>Bạn có chắc chắn muốn xóa <strong>' + name + '</strong>?</p>' +
            '<p class="text-muted mb-0">Thao tác này không thể hoàn tác.</p>' +
            '</div>' +
            '<div class="modal-footer">' +
            '<button type="button" class="btn btn-outline-secondary btn-sm" data-bs-dismiss="modal">Hủy</button>' +
            '<a href="' + url + '" class="btn btn-danger btn-sm btn-confirm-delete">' +
            '<i class="fa-solid fa-trash-can"></i> Xóa</a>' +
            '</div>' +
            '</div></div></div>'
        );

        $('body').append(confirmModal);
        var modal = new bootstrap.Modal(document.getElementById('confirmDeleteModal'));
        modal.show();

        confirmModal.on('hidden.bs.modal', function () {
            $(this).remove();
        });
    });

    /* -----------------------------------------------------------
       Toast Notification
       ----------------------------------------------------------- */
    window.showToast = function (type, message, duration) {
        duration = duration || 3500;
        var iconClass = type === 'success' ? 'fa-circle-check' :
                        type === 'error' ? 'fa-circle-xmark' :
                        type === 'warning' ? 'fa-triangle-exclamation' : 'fa-circle-info';

        var toast = $(
            '<div class="toast-notification toast-' + type + '">' +
            '<span class="toast-icon"><i class="fa-solid ' + iconClass + '"></i></span>' +
            '<span class="toast-message">' + message + '</span>' +
            '<button class="toast-close" onclick="$(this).parent().remove()">' +
            '<i class="fa-solid fa-xmark"></i></button>' +
            '</div>'
        );

        $('#toastContainer').append(toast);

        setTimeout(function () {
            toast.css('animation', 'slideOutRight 0.3s ease forwards');
            setTimeout(function () { toast.remove(); }, 300);
        }, duration);
    };

    /* -----------------------------------------------------------
       Image Gallery for Product Detail
       ----------------------------------------------------------- */
    $(document).on('click', '.product-thumbnails .thumb-item', function (e) {
        e.preventDefault();
        var imgSrc = $(this).find('img').attr('src');
        $('.product-main-image img').attr('src', imgSrc);
        $('.product-thumbnails .thumb-item').removeClass('active');
        $(this).addClass('active');
    });

    $(document).on('click', '.product-main-image', function () {
        $(this).toggleClass('zoomed');
    });

    // Lightbox
    window.openLightbox = function (src) {
        var $overlay = $(
            '<div class="lightbox-overlay">' +
            '<button class="lightbox-close"><i class="fa-solid fa-xmark"></i></button>' +
            '<img src="' + src + '" alt="Product image" />' +
            '</div>'
        );
        $('body').append($overlay).addClass('overflow-hidden');
        setTimeout(function () { $overlay.addClass('active'); }, 10);

        $overlay.on('click', function (e) {
            if ($(e.target).is('.lightbox-overlay') || $(e.target).is('.lightbox-close') || $(e.target).closest('.lightbox-close').length) {
                $overlay.removeClass('active');
                setTimeout(function () {
                    $overlay.remove();
                    $('body').removeClass('overflow-hidden');
                }, 300);
            }
        });
    };

    $(document).on('click', '.product-zoom-badge', function (e) {
        e.stopPropagation();
        var src = $('.product-main-image img').attr('src');
        openLightbox(src);
    });

    /* -----------------------------------------------------------
       Quantity +/- Buttons
       ----------------------------------------------------------- */
    $(document).on('click', '.quantity-btn-plus', function () {
        var $input = $(this).siblings('input');
        var max = parseInt($input.attr('max')) || 999;
        var current = parseInt($input.val()) || 1;
        if (current < max) {
            $input.val(current + 1).trigger('change');
        }
    });

    $(document).on('click', '.quantity-btn-minus', function () {
        var $input = $(this).siblings('input');
        var min = parseInt($input.attr('min')) || 1;
        var current = parseInt($input.val()) || 1;
        if (current > min) {
            $input.val(current - 1).trigger('change');
        }
    });

    $(document).on('change', '.quantity-control input', function () {
        var $input = $(this);
        var min = parseInt($input.attr('min')) || 1;
        var max = parseInt($input.attr('max')) || 999;
        var val = parseInt($input.val()) || 1;
        if (val < min) val = min;
        if (val > max) val = max;
        $input.val(val);
        var productId = $input.data('product-id');
        if (productId !== undefined) {
            updateCartItem(productId, val);
        }
    });

    /* -----------------------------------------------------------
       Auto-hide Alerts
       ----------------------------------------------------------- */
    function autoHideAlerts() {
        setTimeout(function () {
            $('.alert-toast').each(function () {
                var $alert = $(this);
                $alert.fadeOut(500, function () {
                    $alert.remove();
                });
            });
        }, 4000);
    }
    autoHideAlerts();

    /* -----------------------------------------------------------
       Smooth Scroll
       ----------------------------------------------------------- */
    $(document).on('click', 'a[href^="#"]', function (e) {
        var target = $(this.getAttribute('href'));
        if (target.length) {
            e.preventDefault();
            $('html, body').animate({
                scrollTop: target.offset().top - 80
            }, 500);
        }
    });

    /* -----------------------------------------------------------
       Filter Sidebar Toggle (Mobile)
       ----------------------------------------------------------- */
    $(document).on('click', '#filterToggle', function () {
        $('.sidebar-filter').toggleClass('show');
    });

    $(document).on('click', '.filter-title', function () {
        var $section = $(this).closest('.filter-section');
        var $content = $section.find('.filter-content');
        $content.slideToggle(200);
        $(this).toggleClass('collapsed');
    });

    /* -----------------------------------------------------------
       Tab Switching
       ----------------------------------------------------------- */
    $(document).on('click', '[data-tab-target]', function (e) {
        e.preventDefault();
        var target = $(this).data('tab-target');
        var $parent = $(this).closest('.nav-tabs-wrapper, .product-tabs');
        $parent.find('[data-tab-target]').removeClass('active');
        $(this).addClass('active');
        $parent.find('.tab-pane').removeClass('show active');
        $(target).addClass('show active');
    });

    /* -----------------------------------------------------------
       Compare Checkbox (Product List)
       ----------------------------------------------------------- */
    $(document).on('change', '.compare-check', function () {
        var maxCompare = 4;
        var checked = $('.compare-check:checked').length;
        if (checked > maxCompare) {
            $(this).prop('checked', false);
            showToast('warning', 'Chỉ có thể so sánh tối đa ' + maxCompare + ' sản phẩm.');
        }
    });

    /* -----------------------------------------------------------
       Wishlist Toggle
       ----------------------------------------------------------- */
    $(document).on('click', '.btn-wishlist', function (e) {
        e.preventDefault();
        e.stopPropagation();
        var $btn = $(this);
        var productId = $btn.data('product-id');

        $.ajax({
            url: '/Account/ToggleWishlist',
            type: 'POST',
            data: {
                productId: productId,
                __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').first().val()
            },
            success: function (response) {
                if (response.success) {
                    $btn.toggleClass('active');
                    var $icon = $btn.find('i');
                    if ($btn.hasClass('active')) {
                        $icon.removeClass('fa-regular').addClass('fa-solid');
                        showToast('success', 'Đã thêm vào danh sách yêu thích.');
                    } else {
                        $icon.removeClass('fa-solid').addClass('fa-regular');
                        showToast('success', 'Đã xóa khỏi danh sách yêu thích.');
                    }
                } else if (response.redirect) {
                    window.location.href = '/Account/Login';
                }
            },
            error: function () {
                showToast('error', 'Lỗi kết nối.');
            }
        });
    });

    /* -----------------------------------------------------------
       Quick View
       ----------------------------------------------------------- */
    $(document).on('click', '.btn-quick-view', function (e) {
        e.preventDefault();
        var productId = $(this).data('product-id');

        $.ajax({
            url: '/Product/QuickView',
            type: 'GET',
            data: { id: productId },
            success: function (html) {
                var $modal = $(html);
                $('body').append($modal);
                var modal = new bootstrap.Modal($modal[0]);
                modal.show();
                $modal.on('hidden.bs.modal', function () { $(this).remove(); });
            },
            error: function () {
                showToast('error', 'Không thể tải thông tin sản phẩm.');
            }
        });
    });

    /* -----------------------------------------------------------
       Number Formatting
       ----------------------------------------------------------- */
    window.formatCurrency = function (amount) {
        return amount.toLocaleString('vi-VN') + '₫';
    };

    /* -----------------------------------------------------------
       Lazy Load Images
       ----------------------------------------------------------- */
    if ('IntersectionObserver' in window) {
        var imageObserver = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    var img = entry.target;
                    if (img.dataset.src) {
                        img.src = img.dataset.src;
                        img.removeAttribute('data-src');
                        imageObserver.unobserve(img);
                    }
                }
            });
        }, { rootMargin: '100px' });

        $('img[data-src]').each(function () {
            imageObserver.observe(this);
        });
    }

    /* -----------------------------------------------------------
       Sticky Add-to-Cart (Product Detail)
       ----------------------------------------------------------- */
    if ($('.sticky-addtocart').length) {
        $(window).on('scroll', function () {
            var $trigger = $('.product-detail-addtocart');
            if ($trigger.length && $(this).scrollTop() > $trigger.offset().top + $trigger.outerHeight()) {
                $('.sticky-addtocart').addClass('show');
            } else {
                $('.sticky-addtocart').removeClass('show');
            }
        });
    }

});
