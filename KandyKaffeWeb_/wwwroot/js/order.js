
var dataTable;

$(document).ready(function () {
    loadDataTable();
});

// Helper function to get property value (handles both camelCase and PascalCase)
function getProperty(obj, propName) {
    if (!obj) return null;
    // Try PascalCase first, then camelCase
    return obj[propName] || obj[propName.charAt(0).toLowerCase() + propName.slice(1)] || null;
}

function loadDataTable() {
    // Get status filter from URL
    var urlParams = new URLSearchParams(window.location.search);
    var statusFilter = urlParams.get('status') || 'all';
    
    // Destroy existing DataTable if it exists
    if (dataTable) {
        dataTable.destroy();
    }
    
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Order/GetAll",
            "type": "GET",
            "dataSrc": function(json) {
                console.log("API Response:", json); // Debug log
                
                // Check for errors
                if (json.error) {
                    console.error("API Error:", json.error);
                    return [];
                }
                
                // Return data array
                var data = json.data || [];
                console.log("Data array:", data); // Debug log
                
                if (data.length > 0) {
                    console.log("First order sample:", data[0]); // Debug log
                }
                
                // Simple client-side filtering if status is not 'all'
                if (statusFilter && statusFilter !== 'all' && Array.isArray(data)) {
                    data = data.filter(function(order) {
                        var orderStatus = (getProperty(order, 'Status') || '').toString().toLowerCase().replace(/\s+/g, '');
                        var filterStatus = statusFilter.toLowerCase().replace(/\s+/g, '');
                        
                        // Handle "ReadyForPickup" variations
                        if (filterStatus === 'readyforpickup') {
                            return orderStatus === 'readyforpickup' || 
                                   (orderStatus.includes('ready') && orderStatus.includes('pickup'));
                        }
                        
                        return orderStatus === filterStatus;
                    });
                }
                
                return data;
            },
            "error": function(xhr, error, thrown) {
                console.error("DataTable AJAX Error:", error, thrown);
                console.error("Response:", xhr.responseText);
            }
        },
        "order": [[0, "desc"]],
        "columns": [
            { 
                "data": null,
                "width": "10%",
                "render": function (data, type, row) {
                    var id = getProperty(row, 'OrderHeaderId');
                    return `<span class="badge bg-primary badge-status px-3 py-2">${id || '-'}</span>`;
                }
            },
            { 
                "data": null,
                "width": "18%",
                "render": function (data, type, row) {
                    var email = getProperty(row, 'Email');
                    return email ? `<span class="fw-semibold text-dark">${email}</span>` : '<span class="text-muted">-</span>';
                }
            },
            { 
                "data": null,
                "width": "20%",
                "render": function (data, type, row) {
                    var firstName = getProperty(row, 'FirstName') || '';
                    var lastName = getProperty(row, 'LastName') || '';
                    var fullName = (firstName + ' ' + lastName).trim() || '-';
                    return `<span class="fw-semibold text-dark">${fullName}</span>`;
                }
            },
            { 
                "data": null,
                "width": "15%",
                "render": function (data, type, row) {
                    var phone = getProperty(row, 'Phone');
                    return phone ? `<span class="text-dark">${phone}</span>` : '<span class="text-muted">-</span>';
                }
            },
            { 
                "data": null,
                "width": "15%",
                "render": function (data, type, row) {
                    var status = getProperty(row, 'Status');
                    if (!status) return '<span class="badge bg-secondary badge-status">-</span>';
                    
                    var statusLower = status.toString().toLowerCase();
                    var statusIcon = 'bi-circle';
                    var statusBg = 'bg-secondary';
                    var displayStatus = status;
                    
                    if (statusLower === 'pending') {
                        statusIcon = 'bi-clock-history';
                        statusBg = 'bg-warning';
                    } else if (statusLower === 'approved') {
                        statusIcon = 'bi-check-circle-fill';
                        statusBg = 'bg-success';
                    } else if (statusLower === 'completed') {
                        statusIcon = 'bi-check2-all';
                        statusBg = 'bg-success';
                    } else if (statusLower === 'cancelled') {
                        statusIcon = 'bi-x-circle-fill';
                        statusBg = 'bg-danger';
                    } else if (statusLower.includes('ready') && statusLower.includes('pickup')) {
                        statusIcon = 'bi-box-seam-fill';
                        statusBg = 'bg-info';
                        displayStatus = 'Ready for Pickup';
                    }
                    
                    return `<span class="badge ${statusBg} badge-status text-white">
                                <i class="bi ${statusIcon} me-1"></i>${displayStatus}
                            </span>`;
                }
            },
            { 
                "data": null,
                "width": "12%",
                "render": function (data, type, row) {
                    var total = parseFloat(getProperty(row, 'OrderTotal') || 0).toFixed(2);
                    return `<i class="bi bi-currency-dollar text-success me-1"></i>
                            <span class="fw-bold text-success" style="font-size: 1.05rem;">$${total}</span>`;
                }
            },
            {
                "data": null,
                "width": "18%",
                "orderable": false,
                "render": function (data, type, row) {
                    var orderId = getProperty(row, 'OrderHeaderId');
                    return `
                        <div class="text-center d-flex justify-content-center gap-2">
               
                           <a href="/Order/OrderDetails?orderId=${orderId} 
                           "class="btn btn-primary btn-sm shadow-sm text-white" title="View Order Details">
                           <i class="bi bi-eye-fill me-1"></i>
                           </a>
                        </div>`;
                }
            }
        ],
        "language": {
            "emptyTable": '<div class="text-center py-5"><i class="bi bi-inbox display-4 text-muted mb-3"></i><p class="text-muted">No orders found</p></div>',
            "loadingRecords": '<div class="text-center py-3"><i class="bi bi-hourglass-split me-2"></i>Loading orders...</div>',
            "processing": '<div class="text-center py-3"><i class="bi bi-arrow-repeat me-2"></i>Processing...</div>'
        }
    });
}