// Home Page - Product Grid Functionality
// KandyKaffe Menu

let currentlyLoaded = 8; // Initially show 8 cards (2 rows of 4)
const loadIncrement = 8; // Load 8 more cards each time
let currentCategory = 'all';

// Initialize on page load
document.addEventListener('DOMContentLoaded', () => {
    updateLoadMoreButton();
});

// Tab switching
document.querySelectorAll('.menu-tab').forEach(tab => {
    tab.addEventListener('click', () => {
        document.querySelectorAll('.menu-tab').forEach(t => t.classList.remove('active'));
        tab.classList.add('active');
        currentCategory = tab.getAttribute('data-target');

        // Reset to initial load count when switching categories
        currentlyLoaded = 8;

        filterAndDisplayCards();
        updateLoadMoreButton();
    });
});

// Filter and display cards based on category and load count
function filterAndDisplayCards() {
    const allCards = document.querySelectorAll('.menu-card-wrapper');
    let visibleCount = 0;

    allCards.forEach(card => {
        const cardCategory = card.getAttribute('data-category');
        const matchesCategory = currentCategory === 'all' || cardCategory === currentCategory;

        if (matchesCategory) {
            if (visibleCount < currentlyLoaded) {
                card.classList.remove('hidden-card');
                card.style.display = 'block';
                visibleCount++;
            } else {
                card.classList.add('hidden-card');
                card.style.display = 'none';
            }
        } else {
            card.style.display = 'none';
        }
    });
}

// Load more cards
function loadMore() {
    currentlyLoaded += loadIncrement;
    filterAndDisplayCards();
    updateLoadMoreButton();
}

// Update Load More button visibility
function updateLoadMoreButton() {
    const allCards = document.querySelectorAll('.menu-card-wrapper');
    let categoryCardCount = 0;

    allCards.forEach(card => {
        const cardCategory = card.getAttribute('data-category');
        if (currentCategory === 'all' || cardCategory === currentCategory) {
            categoryCardCount++;
        }
    });

    const loadMoreContainer = document.getElementById('load-more-container');
    if (currentlyLoaded >= categoryCardCount) {
        loadMoreContainer.style.display = 'none';
    } else {
        loadMoreContainer.style.display = 'block';
    }
}

// Action button functions
function addToCart(productId) {
    // Get the product details URL (set by the Razor view)
    const url = window.productDetailsUrl || '/Home/ProductDetails';
    window.location.href = `${url}?productId=${productId}`;
}

function addQuantity(productId) {
    // Implement quantity increase logic
    console.log('Add quantity for product:', productId);
    // TODO: Add your quantity increase logic here
}

function addToFavorites(productId) {
    // Implement favorites logic
    console.log('Add to favorites:', productId);
    // TODO: Add your favorites logic here
}
