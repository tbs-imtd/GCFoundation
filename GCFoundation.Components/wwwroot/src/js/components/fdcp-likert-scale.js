class FDCPLikertScale {
    static horizontalClass = 'fdcp-likert-scale--horizontal';
    static stackedLabelsClass = 'fdcp-likert-scale--stacked-labels';
    static desktopClass = 'fdcp-likert-scale--desktop-layout';

    // GCDS tablet and desktop breakpoints, in em.
    static tabletMinWidthEm = 48;
    static desktopMinWidthEm = 64;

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
            const containerEntry = entries.find(
                entry => entry.target === this.container
            );
            const containerWidth = containerEntry?.borderBoxSize?.[0]?.inlineSize;
            const containerResized = containerEntry !== undefined
                && containerWidth !== this.lastObservedWidth;
            const labelTextResized = entries.some(
                entry => entry.target !== this.container
            );

            if (containerResized) {
                this.lastObservedWidth = containerWidth;
            }

            if (containerResized || labelTextResized) {
                scheduleUpdate();
            }
        });
        this.labelLayoutObserver.observe(this.container);
        this.labelTexts.forEach(text => {
            this.labelLayoutObserver.observe(text);
        });

        this.breakpointMedia = [
            FDCPLikertScale.tabletMinWidthEm,
            FDCPLikertScale.desktopMinWidthEm
        ].map(minWidth => window.matchMedia(`(width >= ${minWidth}em)`));
        this.breakpointMedia.forEach(media => {
            media.addEventListener('change', scheduleUpdate);
        });

        document.fonts?.ready.then(scheduleUpdate);
        scheduleUpdate();
    }

    updateResponsiveLabelLayout() {
        const {
            horizontalClass,
            stackedLabelsClass,
            desktopClass,
            tabletMinWidthEm,
            desktopMinWidthEm
        } = FDCPLikertScale;

        this.element.classList.remove(
            horizontalClass,
            stackedLabelsClass,
            desktopClass
        );
        this.resetCardDimensions();

        if (!this.grid) {
            return;
        }

        const rootFontSize = Number.parseFloat(
            getComputedStyle(document.documentElement).fontSize
        ) || 16;
        const width = this.container.getBoundingClientRect().width;
        if (width < tabletMinWidthEm * rootFontSize) {
            return;
        }

        this.element.classList.add(horizontalClass);

        if (width >= desktopMinWidthEm * rootFontSize) {
            this.element.classList.add(desktopClass);
            if (!this.cardsOverflow()) {
                return;
            }

            this.element.classList.remove(desktopClass, stackedLabelsClass);
            this.resetCardDimensions();
        }

        if (!this.cardsOverflow()) {
            return;
        }

        this.element.classList.remove(horizontalClass, stackedLabelsClass);
        this.resetCardDimensions();
    }

    cardsOverflow() {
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

        this.element.classList.toggle(
            FDCPLikertScale.stackedLabelsClass,
            anyLabelWrapped
        );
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
