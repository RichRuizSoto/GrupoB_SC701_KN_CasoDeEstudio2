document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("[data-alert-close]").forEach((button) => {
        button.addEventListener("click", () => button.closest(".alert")?.remove());
    });

    document.querySelectorAll("form[data-confirm]").forEach((form) => {
        form.addEventListener("submit", (event) => {
            const message = form.dataset.confirm;
            if (message && !window.confirm(message)) {
                event.preventDefault();
            }
        });
    });

    const orderForm = document.querySelector("[data-order-form]");
    if (!orderForm) {
        return;
    }

    const list = orderForm.querySelector("[data-order-list]");
    const addButton = orderForm.querySelector("[data-add-order-item]");
    const template = document.querySelector("#order-item-template");
    const totalOutput = orderForm.querySelector("[data-order-total]");
    const money = new Intl.NumberFormat("es-CR", {
        style: "currency",
        currency: "CRC",
        minimumFractionDigits: 2
    });

    if (!list || !addButton || !template || !totalOutput) {
        return;
    }

    const rows = () => Array.from(list.querySelectorAll("[data-order-item]"));

    const updateRow = (row) => {
        const select = row.querySelector("[data-product-select]");
        const quantityInput = row.querySelector("[data-quantity]");
        const output = row.querySelector("[data-line-total]");

        if (!select || !quantityInput || !output) {
            return 0;
        }

        const option = select.selectedOptions[0];
        const price = Number(option?.dataset.price ?? 0);
        const stock = Number(option?.dataset.stock ?? 0);
        const quantity = Math.max(Number(quantityInput.value) || 0, 0);

        if (stock > 0) {
            quantityInput.max = String(stock);
        } else {
            quantityInput.removeAttribute("max");
        }

        const subtotal = price * quantity;
        output.textContent = money.format(subtotal);
        return subtotal;
    };

    const updateProductOptions = () => {
        const selects = rows()
            .map((row) => row.querySelector("[data-product-select]"))
            .filter(Boolean);
        const selectedValues = selects.map((select) => select.value).filter(Boolean);

        selects.forEach((select) => {
            Array.from(select.options).forEach((option) => {
                if (!option.value) {
                    return;
                }

                option.disabled =
                    option.value !== select.value && selectedValues.includes(option.value);
            });
        });
    };

    const updateSummary = () => {
        const total = rows().reduce((sum, row) => sum + updateRow(row), 0);
        totalOutput.textContent = money.format(total);

        const removeButtons = rows().map((row) => row.querySelector("[data-remove-order-item]"));
        removeButtons.forEach((button) => {
            if (button) {
                button.disabled = removeButtons.length === 1;
            }
        });

        updateProductOptions();
    };

    const reindex = () => {
        rows().forEach((row, index) => {
            const number = row.querySelector("[data-item-number]");
            if (number) {
                number.textContent = String(index + 1);
            }

            row.querySelectorAll("[name]").forEach((element) => {
                element.name = element.name.replace(/Items\[\d+\]/, `Items[${index}]`);
            });

            row.querySelectorAll("[id]").forEach((element) => {
                element.id = element.id.replace(/Items_\d+_/, `Items_${index}_`);
            });

            row.querySelectorAll("label[for]").forEach((label) => {
                label.htmlFor = label.htmlFor.replace(/Items_\d+_/, `Items_${index}_`);
            });

            row.querySelectorAll("[data-valmsg-for]").forEach((element) => {
                element.dataset.valmsgFor = element.dataset.valmsgFor
                    .replace(/Items\[\d+\]/, `Items[${index}]`);
            });
        });
    };

    addButton.addEventListener("click", () => {
        const index = rows().length;
        const markup = template.innerHTML
            .replaceAll("__index__", String(index))
            .replaceAll("__number__", String(index + 1));

        list.insertAdjacentHTML("beforeend", markup);
        updateSummary();

        rows().at(-1)?.querySelector("[data-product-select]")?.focus();
    });

    list.addEventListener("click", (event) => {
        const button = event.target.closest("[data-remove-order-item]");
        if (!button || rows().length === 1) {
            return;
        }

        button.closest("[data-order-item]")?.remove();
        reindex();
        updateSummary();
    });

    list.addEventListener("input", (event) => {
        if (event.target.matches("[data-quantity]")) {
            updateSummary();
        }
    });

    list.addEventListener("change", (event) => {
        if (event.target.matches("[data-product-select]")) {
            updateSummary();
        }
    });

    updateSummary();
});
