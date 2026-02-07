
var dataTable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Order/GetAll",
            "type": "GET",
            "dataSrc": function (json) {
                console.log("API Response:", json);

                if (json.error) {
                    console.error("API Error:", json.error);
                    return [];
                }

                return json.data || [];
            },
            "error": function (xhr, error, thrown) {
                console.error("DataTable AJAX Error:", error, thrown);
                console.error("Response:", xhr.responseText);
            }
        },
        "order": [[0, "desc"]],
        "columns": [
            {
                "data": "orderHeaderId",
                "width": "15%",
                "render": function (data, type, row) {
                    return `<span class="badge bg-primary badge-status px-3 py-2">#${data}</span>`;
                }
            },
            {
                "data": "orderDate",
                "width": "25%",
                "render": function (data, type, row) {
                    var date = new Date(data);
                    return `<span class="text-dark">${date.toLocaleDateString()} ${date.toLocaleTimeString()}</span>`;
                }
            },
            {
                "data": "status",
                "width": "20%",
                "render": function (data, type, row) {
                    var statusLower = (data || '').toLowerCase();
                    var statusIcon = 'bi-circle';
                    var statusBg = 'bg-secondary';
                    var displayStatus = data;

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
                "data": "orderTotal",
                "width": "20%",
                "render": function (data, type, row) {
                    var total = parseFloat(data || 0).toFixed(2);
                    return `<i class="bi bi-currency-dollar text-success me-1"></i>
                            <span class="fw-bold text-success" style="font-size: 1.05rem;">$${total}</span>`;
                }
            },
            {
                "data": null,
                "width": "20%",
                "orderable": false,
                "render": function (data, type, row) {
                    return `
                        <div class="text-center">
                            <a href="/Order/OrderDetails?orderId=${row.orderHeaderId}" 
                               class="btn btn-primary btn-sm shadow-sm text-white" 
                               title="View Order Details">
                                <i class="bi bi-eye-fill me-1"></i>View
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
