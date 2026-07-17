/* Inicialização do DataTables na lista de melhorias */
(function () {
    "use strict";
    var el = document.getElementById("tblMelhorias");
    if (!el || typeof $ === "undefined" || !$.fn.DataTable) return;

    var table = $(el).DataTable({
        responsive: true,
        pageLength: 10,
        lengthMenu: [[10, 25, 50, -1], [10, 25, 50, "Todas"]],
        order: [[5, "desc"]],           // por data de criação, mais recente primeiro
        columnDefs: [
            { targets: 6, orderable: false, searchable: false } // coluna de ações
        ],
        language: {
            search: "",
            searchPlaceholder: "Buscar melhorias...",
            lengthMenu: "Exibir _MENU_ por página",
            info: "Mostrando _START_–_END_ de _TOTAL_ ideias",
            infoEmpty: "Nenhuma ideia",
            infoFiltered: "(filtrado de _MAX_ no total)",
            zeroRecords: "Nenhuma melhoria corresponde à busca",
            emptyTable: "Nenhuma melhoria cadastrada",
            paginate: { first: "«", last: "»", next: "›", previous: "‹" }
        }
    });

    // Filtro por status (coluna 3) via select da toolbar
    var statusFilter = document.getElementById("statusFilter");
    if (statusFilter) {
        statusFilter.addEventListener("change", function () {
            var val = this.value ? "^" + this.value + "$" : "";
            table.column(3).search(val, true, false).draw();
        });
    }
})();
