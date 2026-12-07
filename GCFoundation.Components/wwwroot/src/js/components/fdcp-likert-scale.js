class FDCPLikertScale {
    constructor(element) {
        this.element = element;
        if (this.element.dataset.fdcpLikertScaleInitialized === 'true') {
            return;
        }
        this.element.dataset.fdcpLikertScaleInitialized = 'true';

        this.inputs = Array.from(
            this.element.querySelectorAll(
                '.fdcp-likert-scale__input[type="radio"]'
            )
        );
        this.cards = Array.from(
            this.element.querySelectorAll('.fdcp-likert-scale__card')
        );
        this.grid = this.element.querySelector(
            '.fdcp-likert-scale__grid'
        );
        this.error = this.element.querySelector(
            '.fdcp-likert-scale__error'
        );
        this.labelTexts = Array.from(
            this.element.querySelectorAll(
                '.fdcp-likert-scale__label-text'
            )
        );
        this.required = this.inputs.some(input => input.required);
        this.errorSummaryMessage = this.element.dataset.requiredSummaryMessage
            || this.error?.textContent.trim()
            || 'Choose an option to continue.';
        this.handlingInvalidEvent = false;

        if (this.required) {
            this.bindValidation();
        }

        this.bindResponsiveLabelLayout();
    }

    bindResponsiveLabelLayout() {
        if (this.labelTexts.length === 0) {
            return;
        }

        this.container = this.element.closest('.fdcp-likert-scale__outer')
            || this.element;
        this.lastObservedWidth = null;
        this.labelLayoutFrame = null;

        const scheduleUpdate = () => {
            if (this.labelLayoutFrame !== null) {
                cancelAnimationFrame(this.labelLayoutFrame);
            }

            this.labelLayoutFrame = requestAnimationFrame(() => {
                this.labelLayoutFrame = null;
                this.updateResponsiveLabelLayout();
            });
        };

        this.labelLayoutObserver = new ResizeObserver(entries => {
            const width = entries[0]?.contentRect.width;
            if (width === this.lastObservedWidth) {
                return;
            }

            this.lastObservedWidth = width;
            scheduleUpdate();
        });
        this.labelLayoutObserver.observe(this.container);

        document.fonts?.ready.then(scheduleUpdate);
        scheduleUpdate();
    }

    updateResponsiveLabelLayout() {
        const horizontalClass = 'fdcp-likert-scale--horizontal';
        const stackedClass = 'fdcp-likert-scale--stacked-labels';
        const tabletClass = 'fdcp-likert-scale--tablet-layout';
        this.element.classList.remove(
            horizontalClass,
            stackedClass,
            tabletClass
        );
        this.resetCardDimensions();

        const rootFontSize = Number.parseFloat(
            getComputedStyle(document.documentElement).fontSize
        ) || 16;
        const tabletMinWidth = 48 * rootFontSize;
        const desktopMinWidth = 64 * rootFontSize;
        const width = this.container.getBoundingClientRect().width;
        if (!this.grid || width < tabletMinWidth) {
            return;
        }

        this.element.classList.add(horizontalClass);

        if (width >= desktopMinWidth) {
            if (!this.applyHorizontalCardLayout(stackedClass)) {
                return;
            }

            this.element.classList.remove(stackedClass);
            this.resetCardDimensions();
        }

        this.element.classList.add(tabletClass);
        if (!this.applyHorizontalCardLayout(stackedClass)) {
            return;
        }

        this.element.classList.remove(
            horizontalClass,
            tabletClass,
            stackedClass
        );
        this.resetCardDimensions();
    }

    applyHorizontalCardLayout(stackedClass) {
        const anyLabelWrapped = this.labelTexts.some(text => {
            const input = text
                .closest('.fdcp-likert-scale__card')
                ?.querySelector('.fdcp-likert-scale__input');
            if (!input) {
                return false;
            }

            const textTop = text.getBoundingClientRect().top;
            return textTop >= input.getBoundingClientRect().bottom - 1;
        });

        this.element.classList.toggle(stackedClass, anyLabelWrapped);
        return this.matchCardDimensions();
    }

    resetCardDimensions() {
        this.cards.forEach(card => {
            card.style.removeProperty('flex');
            card.style.removeProperty('inline-size');
            card.style.removeProperty('min-inline-size');
            card.style.removeProperty('min-height');
        });
    }

    matchCardDimensions() {
        if (!this.grid || this.cards.length === 0) {
            return false;
        }

        this.cards.forEach(card => {
            card.style.flex = '0 0 min-content';
            card.style.inlineSize = 'min-content';
            card.style.minInlineSize = 'min-content';
        });

        const minimumWidth = Math.ceil(Math.max(
            ...this.cards.map(card => card.getBoundingClientRect().width)
        ));
        const gridWidth = this.grid.getBoundingClientRect().width;
        const columnGap = Number.parseFloat(
            getComputedStyle(this.grid).columnGap
        ) || 0;
        const columnCount = Math.min(
            this.cards.length,
            Math.max(
                1,
                Math.floor(
                    (gridWidth + columnGap) / (minimumWidth + columnGap)
                )
            )
        );
        const sharedWidth = Math.max(
            minimumWidth,
            (gridWidth - columnGap * (columnCount - 1)) / columnCount
        );

        this.cards.forEach(card => {
            card.style.flex = `0 0 ${sharedWidth}px`;
            card.style.inlineSize = `${sharedWidth}px`;
            card.style.minInlineSize = `${sharedWidth}px`;
        });

        const maximumHeight = Math.max(
            0,
            ...this.cards.map(card => card.getBoundingClientRect().height)
        );

        this.cards.forEach(card => {
            card.style.minHeight = `${maximumHeight}px`;
        });

        return columnCount < this.cards.length;
    }

    bindValidation() {
        this.inputs.forEach(input => {
            input.addEventListener('change', () => {
                if (this.element.classList.contains(
                    'fdcp-likert-scale--error'
                )) {
                    this.validate();
                }
            });

            input.addEventListener('invalid', event => {
                event.preventDefault();

                if (this.handlingInvalidEvent) {
                    return;
                }

                this.handlingInvalidEvent = true;
                this.validate({ focus: true });
                queueMicrotask(() => {
                    this.handlingInvalidEvent = false;
                });
            });
        });

        this.element.addEventListener('focusout', event => {
            if (!this.element.contains(event.relatedTarget)) {
                this.validate();
            }
        });

        const form = this.inputs[0]?.form || this.element.closest('form');
        form?.addEventListener('submit', event => {
            if (!this.validate({ focus: true })) {
                event.preventDefault();
            }
        });
    }

    validate({ focus = false } = {}) {
        const enabledInputs = this.inputs.filter(input => !input.disabled);
        const isValid = !this.required
            || enabledInputs.length === 0
            || enabledInputs.some(input => input.checked);

        this.element.classList.toggle(
            'fdcp-likert-scale--error',
            !isValid
        );

        if (this.error) {
            this.error.hidden = isValid;
        }

        const errorMessage = this.error?.textContent.trim()
            || this.element.dataset.requiredMessage
            || '';

        this.inputs.forEach(input => {
            if (isValid) {
                input.removeAttribute('aria-invalid');
                input.removeAttribute('aria-description');
            } else {
                input.setAttribute('aria-invalid', 'true');
                input.setAttribute('aria-description', errorMessage);
            }
        });

        this.dispatchValidationEvent(isValid, enabledInputs[0]);

        if (!isValid && focus) {
            enabledInputs[0]?.focus();
        }

        return isValid;
    }

    dispatchValidationEvent(isValid, control) {
        if (!control) {
            return;
        }

        if (isValid) {
            control.dispatchEvent(new CustomEvent('gcdsValid', {
                bubbles: true,
                composed: true
            }));
            return;
        }

        control.dispatchEvent(new CustomEvent('gcdsError', {
            bubbles: true,
            composed: true,
            detail: {
                message: this.errorSummaryMessage
            }
        }));
    }
}

window.FDCPLikertScale = FDCPLikertScale;

document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('[data-fdcp-likert-scale]').forEach(element => {
        new FDCPLikertScale(element);
    });
});
