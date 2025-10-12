// ===== ETicaret Admin Panel JavaScript =====

// Sayfa yüklendiğinde çalışacak fonksiyonlar
document.addEventListener('DOMContentLoaded', function() {
    // Sidebar toggle
    initializeSidebar();
    
    // Dashboard kartları
    initializeDashboard();
    
    // Tablo işlemleri
    initializeTables();
    
    // Form işlemleri
    initializeForms();
    
    // Modal işlemleri
    initializeModals();
    
    // Bildirimler
    initializeNotifications();
});

// Sidebar toggle
function initializeSidebar() {
    const sidebarToggle = document.querySelector('.sidebar-toggle');
    const sidebar = document.querySelector('.sidebar');
    const mainContent = document.querySelector('.main-content');
    
    if (sidebarToggle && sidebar && mainContent) {
        sidebarToggle.addEventListener('click', function() {
            sidebar.classList.toggle('active');
            
            if (sidebar.classList.contains('active')) {
                mainContent.style.marginLeft = '250px';
            } else {
                mainContent.style.marginLeft = '0';
            }
        });
        
        // Mobilde sidebar dışına tıklandığında kapat
        document.addEventListener('click', function(e) {
            if (window.innerWidth <= 768) {
                if (!sidebar.contains(e.target) && !sidebarToggle.contains(e.target)) {
                    sidebar.classList.remove('active');
                    mainContent.style.marginLeft = '0';
                }
            }
        });
    }
}

// Dashboard kartları
function initializeDashboard() {
    // Dashboard kartlarına hover efekti
    const dashboardCards = document.querySelectorAll('.dashboard-card');
    dashboardCards.forEach(card => {
        card.addEventListener('mouseenter', function() {
            this.style.transform = 'translateY(-10px)';
        });
        
        card.addEventListener('mouseleave', function() {
            this.style.transform = 'translateY(0)';
        });
    });
    
    // Dashboard verilerini güncelle
    updateDashboardData();
}

// Dashboard verilerini güncelle
function updateDashboardData() {
    // Her 30 saniyede bir dashboard verilerini güncelle
    setInterval(() => {
        fetch('/Home/GetDashboardData')
        .then(response => response.json())
        .then(data => {
            updateDashboardCards(data);
        })
        .catch(error => {
            console.error('Dashboard verileri güncellenemedi:', error);
        });
    }, 30000);
}

// Dashboard kartlarını güncelle
function updateDashboardCards(data) {
    if (data.totalUsers !== undefined) {
        const usersCard = document.querySelector('#totalUsers');
        if (usersCard) {
            usersCard.textContent = data.totalUsers;
        }
    }
    
    if (data.totalProducts !== undefined) {
        const productsCard = document.querySelector('#totalProducts');
        if (productsCard) {
            productsCard.textContent = data.totalProducts;
        }
    }
    
    if (data.totalOrders !== undefined) {
        const ordersCard = document.querySelector('#totalOrders');
        if (ordersCard) {
            ordersCard.textContent = data.totalOrders;
        }
    }
    
    if (data.totalCategories !== undefined) {
        const categoriesCard = document.querySelector('#totalCategories');
        if (categoriesCard) {
            categoriesCard.textContent = data.totalCategories;
        }
    }
}

// Tablo işlemleri
function initializeTables() {
    // Tablo satırlarına hover efekti
    const tableRows = document.querySelectorAll('.admin-table tbody tr');
    tableRows.forEach(row => {
        row.addEventListener('mouseenter', function() {
            this.style.backgroundColor = '#f8f9fa';
        });
        
        row.addEventListener('mouseleave', function() {
            this.style.backgroundColor = '';
        });
    });
    
    // Silme işlemleri
    initializeDeleteActions();
    
    // Sıralama
    initializeTableSorting();
}

// Silme işlemleri
function initializeDeleteActions() {
    const deleteButtons = document.querySelectorAll('.btn-delete');
    deleteButtons.forEach(button => {
        button.addEventListener('click', function(e) {
            e.preventDefault();
            
            const itemId = this.dataset.id;
            const itemName = this.dataset.name;
            const itemType = this.dataset.type || 'öğe';
            
            if (confirm(`"${itemName}" ${itemType}'ini silmek istediğinizden emin misiniz?`)) {
                deleteItem(itemId, itemType);
            }
        });
    });
}

// Öğe sil
function deleteItem(itemId, itemType) {
    const button = document.querySelector(`[data-id="${itemId}"]`);
    const originalText = button.innerHTML;
    
    button.innerHTML = '<span class="admin-loading"></span> Siliniyor...';
    button.disabled = true;
    
    // Silme isteği gönder
    fetch(`/api/${itemType.toLowerCase()}/${itemId}`, {
        method: 'DELETE',
        headers: {
            'Content-Type': 'application/json'
        }
    })
    .then(response => {
        if (response.ok) {
            // Başarılı silme
            showNotification(`${itemType} başarıyla silindi.`, 'success');
            
            // Tablo satırını kaldır
            const row = button.closest('tr');
            if (row) {
                row.style.opacity = '0';
                setTimeout(() => {
                    row.remove();
                }, 300);
            }
        } else {
            throw new Error('Silme işlemi başarısız');
        }
    })
    .catch(error => {
        console.error('Silme hatası:', error);
        showNotification(`${itemType} silinirken bir hata oluştu.`, 'error');
        
        // Button'u eski haline getir
        button.innerHTML = originalText;
        button.disabled = false;
    });
}

// Tablo sıralama
function initializeTableSorting() {
    const sortableHeaders = document.querySelectorAll('.admin-table th[data-sort]');
    
    sortableHeaders.forEach(header => {
        header.addEventListener('click', function() {
            const column = this.dataset.sort;
            const currentOrder = this.dataset.order || 'asc';
            const newOrder = currentOrder === 'asc' ? 'desc' : 'asc';
            
            // Tüm header'lardan order class'ını kaldır
            sortableHeaders.forEach(h => {
                h.classList.remove('sort-asc', 'sort-desc');
                h.dataset.order = '';
            });
            
            // Bu header'a yeni order class'ını ekle
            this.classList.add(`sort-${newOrder}`);
            this.dataset.order = newOrder;
            
            // Tabloyu sırala
            sortTable(column, newOrder);
        });
    });
}

// Tabloyu sırala
function sortTable(column, order) {
    const table = document.querySelector('.admin-table');
    const tbody = table.querySelector('tbody');
    const rows = Array.from(tbody.querySelectorAll('tr'));
    
    rows.sort((a, b) => {
        const aValue = a.querySelector(`[data-${column}]`).textContent;
        const bValue = b.querySelector(`[data-${column}]`).textContent;
        
        if (order === 'asc') {
            return aValue.localeCompare(bValue, 'tr');
        } else {
            return bValue.localeCompare(aValue, 'tr');
        }
    });
    
    // Sıralanmış satırları tabloya ekle
    rows.forEach(row => tbody.appendChild(row));
}

// Form işlemleri
function initializeForms() {
    // Form validasyonları
    const forms = document.querySelectorAll('form[data-validate]');
    forms.forEach(form => {
        form.addEventListener('submit', function(e) {
            if (!validateAdminForm(this)) {
                e.preventDefault();
            }
        });
    });
    
    // Form alanlarına focus efekti
    const formInputs = document.querySelectorAll('.form-control');
    formInputs.forEach(input => {
        input.addEventListener('focus', function() {
            this.parentNode.classList.add('focused');
        });
        
        input.addEventListener('blur', function() {
            if (!this.value) {
                this.parentNode.classList.remove('focused');
            }
        });
    });
}

// Admin form validasyonu
function validateAdminForm(form) {
    let isValid = true;
    const requiredInputs = form.querySelectorAll('input[required], select[required], textarea[required]');
    
    requiredInputs.forEach(input => {
        if (!input.value.trim()) {
            showFieldError(input, 'Bu alan zorunludur.');
            isValid = false;
        } else {
            clearFieldError(input);
        }
        
        // Email validasyonu
        if (input.type === 'email' && input.value) {
            const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            if (!emailRegex.test(input.value)) {
                showFieldError(input, 'Geçerli bir email adresi girin.');
                isValid = false;
            }
        }
        
        // Sayı validasyonu
        if (input.type === 'number' && input.value) {
            if (isNaN(input.value) || parseFloat(input.value) < 0) {
                showFieldError(input, 'Geçerli bir sayı girin.');
                isValid = false;
            }
        }
    });
    
    return isValid;
}

// Alan hatası göster
function showFieldError(input, message) {
    clearFieldError(input);
    
    const errorDiv = document.createElement('div');
    errorDiv.className = 'field-error';
    errorDiv.textContent = message;
    errorDiv.style.color = '#dc3545';
    errorDiv.style.fontSize = '0.875rem';
    errorDiv.style.marginTop = '0.25rem';
    
    input.parentNode.appendChild(errorDiv);
    input.style.borderColor = '#dc3545';
}

// Alan hatasını temizle
function clearFieldError(input) {
    const existingError = input.parentNode.querySelector('.field-error');
    if (existingError) {
        existingError.remove();
    }
    input.style.borderColor = '#e9ecef';
}

// Modal işlemleri
function initializeModals() {
    // Modal açma
    const modalTriggers = document.querySelectorAll('[data-modal]');
    modalTriggers.forEach(trigger => {
        trigger.addEventListener('click', function(e) {
            e.preventDefault();
            const modalId = this.dataset.modal;
            openModal(modalId);
        });
    });
    
    // Modal kapatma
    const modalCloses = document.querySelectorAll('.modal-close, .modal-overlay');
    modalCloses.forEach(close => {
        close.addEventListener('click', function() {
            closeModal(this.closest('.modal'));
        });
    });
    
    // ESC tuşu ile modal kapatma
    document.addEventListener('keydown', function(e) {
        if (e.key === 'Escape') {
            const openModal = document.querySelector('.modal.active');
            if (openModal) {
                closeModal(openModal);
            }
        }
    });
}

// Modal aç
function openModal(modalId) {
    const modal = document.getElementById(modalId);
    if (modal) {
        modal.classList.add('active');
        document.body.style.overflow = 'hidden';
    }
}

// Modal kapat
function closeModal(modal) {
    if (modal) {
        modal.classList.remove('active');
        document.body.style.overflow = '';
    }
}

// Bildirimler
function initializeNotifications() {
    // Mevcut bildirimleri temizle
    const existingNotifications = document.querySelectorAll('.notification');
    existingNotifications.forEach(notification => {
        setTimeout(() => {
            notification.remove();
        }, 5000);
    });
}

// Bildirim göster
function showNotification(message, type = 'info') {
    // Mevcut bildirimleri temizle
    const existingNotifications = document.querySelectorAll('.notification');
    existingNotifications.forEach(notification => notification.remove());
    
    // Yeni bildirim oluştur
    const notification = document.createElement('div');
    notification.className = `notification notification-${type}`;
    notification.innerHTML = `
        <div class="notification-content">
            <span class="notification-message">${message}</span>
            <button class="notification-close">&times;</button>
        </div>
    `;
    
    // Bildirimi sayfaya ekle
    document.body.appendChild(notification);
    
    // Kapatma butonu
    const closeButton = notification.querySelector('.notification-close');
    closeButton.addEventListener('click', () => {
        notification.remove();
    });
    
    // Otomatik kapatma
    setTimeout(() => {
        if (notification.parentNode) {
            notification.remove();
        }
    }, 5000);
    
    // Animasyon
    setTimeout(() => {
        notification.classList.add('show');
    }, 100);
}

// Sayfa yüklendiğinde çalışacak ek fonksiyonlar
window.addEventListener('load', function() {
    // Loading spinner'ları gizle
    const loadingSpinners = document.querySelectorAll('.admin-loading');
    loadingSpinners.forEach(spinner => {
        spinner.style.display = 'none';
    });
    
    // Sayfa başlığını güncelle
    updatePageTitle();
    
    // Breadcrumb güncelle
    updateBreadcrumb();
});

// Sayfa başlığını güncelle
function updatePageTitle() {
    const currentPage = window.location.pathname.split('/').pop();
    const pageTitles = {
        '': 'Dashboard',
        'Category': 'Kategori Yönetimi',
        'Product': 'Ürün Yönetimi',
        'User': 'Kullanıcı Yönetimi',
        'Comment': 'Yorum Yönetimi'
    };
    
    const title = pageTitles[currentPage] || 'Admin Panel';
    document.title = `${title} - ETicaret Admin`;
}

// Breadcrumb güncelle
function updateBreadcrumb() {
    const breadcrumb = document.querySelector('.breadcrumb');
    if (breadcrumb) {
        const currentPage = window.location.pathname.split('/').pop();
        const pageNames = {
            '': 'Dashboard',
            'Category': 'Kategoriler',
            'Product': 'Ürünler',
            'User': 'Kullanıcılar',
            'Comment': 'Yorumlar'
        };
        
        const currentPageName = pageNames[currentPage] || 'Sayfa';
        breadcrumb.innerHTML = `
            <li class="breadcrumb-item"><a href="/">Dashboard</a></li>
            <li class="breadcrumb-item active">${currentPageName}</li>
        `;
    }
}
