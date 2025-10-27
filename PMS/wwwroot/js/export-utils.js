// Simple reusable export of the first HTML table inside a container to Excel (.xls)
// Usage: exportElementTableToExcel('#containerId', 'filename_without_ext')
(function (global) {
    // Build minimal HTML with CSS borders for legacy .xls export (fallback)
    function buildStyledHtmlFromTable(table) {
        var style = '<style>\n' +
            'table{border-collapse:collapse;}\n' +
            'table,th,td{border:1px solid #999;}\n' +
            'th,td{padding:4px; font-family:Arial,Helvetica,sans-serif; font-size:12px;}\n' +
            'th{background:#f5f5f5;font-weight:bold;}\n' +
            'tr:nth-child(even) td{background:#fafafa;}\n' +
            '</style>';
        return '<html><head><meta charset="UTF-8">' + style + '</head><body>' + table.outerHTML + '</body></html>';
    }

    function exportHtmlToExcel(htmlString, filename) {
        var blob = new Blob([htmlString], { type: 'application/vnd.ms-excel' });
        var url = URL.createObjectURL(blob);
        var link = document.createElement('a');
        link.href = url;
        link.download = (filename || 'export') + '.xls';
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        URL.revokeObjectURL(url);
    }

    function exportElementTableToExcel(containerSelector, filename) {
        try {
            var container = document.querySelector(containerSelector);
            if (!container) {
                alert('Không tìm thấy vùng dữ liệu để xuất.');
                return;
            }
            var table = container.querySelector('table');
            if (!table) {
                alert('Không tìm thấy bảng dữ liệu để xuất.');
                return;
            }
            var html = buildStyledHtmlFromTable(table);
            exportHtmlToExcel(html, filename);
        } catch (e) {
            alert('Xuất Excel thất bại: ' + e.message);
        }
    }

    // Export to true .xlsx using SheetJS if available
    function exportElementTableToXlsx(containerSelector, filename) {
        if (!global.XLSX) {
            alert('Thư viện XLSX chưa được nạp.');
            return;
        }
        var container = document.querySelector(containerSelector);
        if (!container) {
            alert('Không tìm thấy vùng dữ liệu để xuất.');
            return;
        }
        var table = container.querySelector('table');
        if (!table) {
            alert('Không tìm thấy bảng dữ liệu để xuất.');
            return;
        }
        // Chuyển table thành worksheet
        var ws = global.XLSX.utils.table_to_sheet(table, { raw: true });

        // Thiết lập độ rộng cột: tên rộng, số hẹp hơn
        var ref = ws['!ref'];
        var cols = [];
        if (ref) {
            var range = global.XLSX.utils.decode_range(ref);
            for (var C = range.s.c; C <= range.e.c; ++C) {
                // Mặc định
                var wch = 10;
                if (C === 0) wch = 6; // STT
                if (C === 1) wch = 26; // Họ và tên
                if (C === 2) wch = 12; // Số TK / mã NV
                cols.push({ wch: wch });
            }
        }
        ws['!cols'] = cols;

        // Thêm border và canh giữa cho số, trái cho cột tên
        if (ref) {
            var range2 = global.XLSX.utils.decode_range(ref);
            for (var R = range2.s.r; R <= range2.e.r; ++R) {
                for (var Cc = range2.s.c; Cc <= range2.e.c; ++Cc) {
                    var addr = global.XLSX.utils.encode_cell({ r: R, c: Cc });
                    var cell = ws[addr];
                    if (!cell) continue;
                    cell.s = cell.s || {};
                    cell.s.border = {
                        top: { style: 'thin', color: { rgb: '999999' } },
                        bottom: { style: 'thin', color: { rgb: '999999' } },
                        left: { style: 'thin', color: { rgb: '999999' } },
                        right: { style: 'thin', color: { rgb: '999999' } }
                    };
                    cell.s.alignment = cell.s.alignment || {};
                    if (Cc === 1) {
                        cell.s.alignment.horizontal = 'left';
                        cell.s.alignment.wrapText = true;
                    } else {
                        cell.s.alignment.horizontal = 'center';
                    }
                    cell.s.alignment.vertical = 'center';
                }
            }
        }

        var wb = global.XLSX.utils.book_new();
        global.XLSX.utils.book_append_sheet(wb, ws, 'Sheet1');
        var fname = (filename || 'export') + '.xlsx';
        global.XLSX.writeFile(wb, fname);
    }

    // Expose to window
    global.exportElementTableToExcel = exportElementTableToExcel;
    global.exportHtmlToExcel = exportHtmlToExcel;
    global.exportElementTableToXlsx = exportElementTableToXlsx;
})(window);


