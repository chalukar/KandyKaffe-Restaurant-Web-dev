// Cart quantity update functionality
function updateQuantity(input) {
    const quantity = parseInt(input.value) || 1;
    const unitPrice = parseFloat(input.getAttribute('data-unit-price')) || 0;
    const cartDetailsId = input.getAttribute('data-cart-details-id');

    // Ensure quantity is at least 1
    if (quantity < 1) {
        input.value = 1;
        return;
    }

    // Calculate item total
    const itemTotal = quantity * unitPrice;

    // Find the item total span in the same card (main cart list)
    const card = input.closest('.card');
    const itemTotalSpan = card.querySelector('.item-total');

    if (itemTotalSpan) {
        itemTotalSpan.textContent = '$' + itemTotal.toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    }

    // Update the Order Summary item for this cart detail
    updateOrderSummaryItem(cartDetailsId, quantity, unitPrice, itemTotal);

    // Update the cart total
    updateCartTotal();

    // Send AJAX request to update quantity on server
    updateQuantityOnServer(cartDetailsId, quantity);
}

function updateOrderSummaryItem(cartDetailsId, quantity, unitPrice, itemTotal) {
    // Find the order summary item with matching cart details id
    const orderSummaryItem = document.querySelector(`.order-summary-item[data-cart-details-id="${cartDetailsId}"]`);

    if (orderSummaryItem) {
        // Update quantity
        const quantitySpan = orderSummaryItem.querySelector('.order-item-quantity');
        if (quantitySpan) {
            quantitySpan.textContent = quantity;
        }

        // Update item total
        const totalSpan = orderSummaryItem.querySelector('.order-item-total');
        if (totalSpan) {
            totalSpan.textContent = '$' + itemTotal.toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        }
    }
}

function updateCartTotal() {
    let cartTotal = 0;

    // Update individual item totals and sum for cart total
    document.querySelectorAll('.quantity-input').forEach(input => {
        const quantity = parseInt(input.value) || 0;
        const unitPrice = parseFloat(input.getAttribute('data-unit-price')) || 0;
        const itemTotal = quantity * unitPrice;
        cartTotal += itemTotal;

        // Update the item total in the cart list
        const card = input.closest('.card');
        const itemTotalSpan = card.querySelector('.item-total');
        if (itemTotalSpan) {
            itemTotalSpan.textContent = '$' + itemTotal.toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        }
    });

    // Update subtotal display
    const subtotalElement = document.querySelector('.cart-subtotal');
    if (subtotalElement) {
        subtotalElement.textContent = '$' + cartTotal.toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    }

    // Update grand total (considering discount)
    const discountElement = document.querySelector('.cart-discount');
    let discount = 0;
    if (discountElement) {
        const discountText = discountElement.textContent.replace(/[^0-9.]/g, '');
        discount = parseFloat(discountText) || 0;
    }

    const grandTotal = cartTotal - discount;
    const grandTotalElement = document.querySelector('.cart-grand-total');
    if (grandTotalElement) {
        grandTotalElement.textContent = '$' + grandTotal.toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, ',');
    }
}

function updateQuantityOnServer(cartDetailsId, quantity) {
    // Send AJAX request to update quantity
    fetch(`/Cart/UpdateQuantity?cartDetailsId=${cartDetailsId}&quantity=${quantity}`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        }
    })
        .then(response => {
            if (!response.ok) {
                console.error('Failed to update quantity on server');
            }
        })
        .catch(error => {
            console.error('Error updating quantity:', error);
        });
}
