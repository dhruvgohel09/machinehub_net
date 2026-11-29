// Password visibility, responsive navigation and real table pagination.
document.addEventListener('DOMContentLoaded', function () {
    document.querySelectorAll('.search-box input').forEach(function (input) {
        input.addEventListener('keydown', function (event) {
            if (event.key !== 'Enter') return;
            event.preventDefault();
            var button = input.closest('.search-box').querySelector('a');
            if (button) button.click();
        });
    });
    document.querySelectorAll('[data-password]').forEach(function (button) {
        button.addEventListener('click', function () {
            var field = document.getElementById(button.dataset.password);
            if (!field) return;
            var visible = field.type === 'password';
            field.type = visible ? 'text' : 'password';
            button.setAttribute('aria-pressed', String(visible));
            button.setAttribute('aria-label', visible ? 'Hide password' : 'Show password');
        });
    });
    document.querySelectorAll('[data-menu]').forEach(function (button) {
        button.setAttribute('aria-expanded', 'false');
        button.addEventListener('click', function () {
            var open = document.body.classList.toggle('nav-open');
            button.setAttribute('aria-expanded', String(open));
        });
    });
    document.addEventListener('click', function (event) {
        if (document.body.classList.contains('nav-open') && !event.target.closest('.sidebar') && !event.target.closest('[data-menu]')) {
            document.body.classList.remove('nav-open');
            document.querySelectorAll('[data-menu]').forEach(function (button) { button.setAttribute('aria-expanded', 'false'); });
        }
    });
    document.querySelectorAll('.paginated').forEach(function (table) {
        var body = table.tBodies[0];
        if (!body) return;
        var rows = Array.from(body.rows);
        var footer = table.closest('.panel').querySelector('[data-pagination]');
        if (!footer) return;
        var size = Math.max(1, Number(table.dataset.pageSize) || 5);
        var pages = Math.max(1, Math.ceil(rows.length / size));
        var page = 1;
        if (!rows.length) {
            var row = body.insertRow();
            row.className = 'empty-row';
            var cell = row.insertCell();
            cell.colSpan = table.tHead.rows[0].cells.length;
            cell.textContent = 'No matching records found.';
        }
        function addButton(container, label, target, disabled, selected) {
            var button = document.createElement('button');
            button.type = 'button';
            button.textContent = label;
            button.disabled = disabled;
            if (selected) { button.className = 'current'; button.setAttribute('aria-current', 'page'); }
            button.addEventListener('click', function () { page = target; render(); });
            container.appendChild(button);
        }
        function render() {
            rows.forEach(function (row, index) { row.hidden = index < (page - 1) * size || index >= page * size; });
            footer.replaceChildren();
            var label = document.createElement('span');
            label.textContent = rows.length ? 'Showing ' + ((page - 1) * size + 1) + ' to ' + Math.min(page * size, rows.length) + ' of ' + rows.length + ' entries' : 'Showing 0 entries';
            footer.appendChild(label);
            var buttons = document.createElement('div');
            buttons.className = 'pagination-buttons';
            addButton(buttons, 'Prev', page - 1, page === 1, false);
            var first = Math.max(1, Math.min(page - 1, pages - 2));
            for (var i = first; i <= Math.min(pages, first + 2); i++) addButton(buttons, String(i), i, false, i === page);
            addButton(buttons, 'Next', page + 1, page === pages, false);
            footer.appendChild(buttons);
        }
        render();
    });
});
