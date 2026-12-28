// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

//slider js
const slider = document.getElementById('range-input');
const numberInput = document.getElementById('number-input');

if (slider && numberInput) {
    slider.addEventListener('input', () => {
        numberInput.value = slider.value;
    });

    numberInput.addEventListener('input', () => {
        let val = parseInt(numberInput.value, 10);

        if (val > 200) {
            val = 200;
            numberInput.value = val;
        }

        if (!isNaN(val) && val >= 20) {
            slider.value = val;
        }
    });

    numberInput.addEventListener('change', () => {
        let val = parseInt(numberInput.value, 10);

        if (isNaN(val) || val < 20) {
            val = 20;
        } else if (val > 200) {
            val = 200;
        }

        numberInput.value = val;
        slider.value = val;
    });
}
//slider js

function escapeHtml(value) {
    return String(value ?? '').replace(/[&<>"']/g, char => ({
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#39;'
    }[char]));
}

//filter js
const filterBtn = document.querySelectorAll('.filterBtn');

filterBtn.forEach(btn => {
    btn.addEventListener('click', () => {
        btn.classList.toggle('active');
    });
});

// Helper to reset all highlighted stalls on the SVG map
function clearStallHighlights() {
    document.querySelectorAll('.mapCanvas svg .stall-matched').forEach(el => {
        el.classList.remove('stall-matched');
        el.style.fill = '';
    });
}

//confirm & results js
const confirmBtn = document.getElementById('confirmBtn');
const matchCountText = document.getElementById('matchCountText');
const resultList = document.getElementById('resultList');
const savedMealsContainer = document.getElementById('savedMeals');

if (confirmBtn && resultList) {
    confirmBtn.addEventListener('click', async () => {
        const budget = parseFloat(slider.value) || 20;
        const activeFilters = Array.from(document.querySelectorAll('.filterBtn.active'))
            .map(b => b.dataset.filter)
            .join(',');

        resultList.innerHTML = '<p>Searching PUP Lagoon stalls...</p>';

        try {
            const url = `/Home/FilterMeals?budget=${encodeURIComponent(budget)}&categories=${encodeURIComponent(activeFilters)}`;
            const res = await fetch(url);
            if (!res.ok) throw new Error(`HTTP ${res.status}`);

            const data = await res.json();

            if (matchCountText) {
                matchCountText.textContent = `${data.totalItems} found meals across ${data.totalStalls} stalls for ₱${budget.toFixed(2)}`;
            }

            clearStallHighlights();

            if (!data.stalls || data.stalls.length === 0) {
                resultList.innerHTML = `<p>No meals found within ₱${budget.toFixed(2)} for the selected filter(s).</p>`;
                return;
            }

            // Light up matched stalls individually by unique StallId
            data.stalls.forEach(s => {
                document.querySelectorAll(`.mapCanvas svg [data-stall-id="${s.stallId}"]`).forEach(el => {
                    el.classList.add('stall-matched');
                });
            });

            resultList.innerHTML = data.stalls.map(stall => `
                <div class="stall-result-card" data-stall-id="${stall.stallId}" style="border:1px solid #ddd; border-radius:8px; padding:10px; margin-bottom:10px; background:#fff; max-width:100%; box-sizing:border-box;">
                    <div style="display:flex; justify-content:space-between; align-items:flex-start; gap:6px; margin-bottom:6px;">
                        <strong style="word-break:break-word; min-width:0;">Stall ${escapeHtml(stall.stallNumber)} — ${escapeHtml(stall.stallName)}</strong>                    </div>
                    <ul style="list-style:none; padding-left:0; margin:0;">
                        ${stall.items.map(item => `
                            <li style="display:flex; justify-content:space-between; align-items:center; gap:8px; padding:4px 0; border-top:1px solid #f0f0f0;">
                                <div style="min-width:0; word-break:break-word;">
                                    <span>${escapeHtml(item.name)}</span>
                                    <small style="color:#6c757d; display:block;">[${escapeHtml(item.category)} • ${escapeHtml(item.priceStatus)}]</small>                                </div>
                                <div style="display:flex; align-items:center; gap:6px; flex-shrink:0;">
                                    <strong>₱${Number(item.price).toFixed(2)}</strong>
                                    <button type="button" class="saveMealBtn btn-maroon" data-item-id="${item.itemId}" style="cursor:pointer;">Save</button>
                                </div>
                            </li>
                        `).join('')}
                    </ul>
                </div>
            `).join('');
        } catch (err) {
            console.error(err);
            clearStallHighlights();
            resultList.innerHTML = '<p>Something went wrong loading the menu.</p>';
        }
    });

    // Spotlight the exact StallId in gold when hovering over its result card
    resultList.addEventListener('mouseover', (e) => {
        const card = e.target.closest('.stall-result-card');
        if (!card) return;
        document.querySelectorAll(`.mapCanvas svg [data-stall-id="${card.dataset.stallId}"]`).forEach(el => {
            el.style.fill = '#ffd700';
        });
    });

    resultList.addEventListener('mouseout', (e) => {
        const card = e.target.closest('.stall-result-card');
        if (!card) return;
        document.querySelectorAll(`.mapCanvas svg [data-stall-id="${card.dataset.stallId}"]`).forEach(el => {
            el.style.fill = '';
        });
    });

    // Handle Save button clicks (redirects guests to Login, saves directly for logged-in users)
    resultList.addEventListener('click', async (e) => {
        const btn = e.target.closest('.saveMealBtn');
        if (!btn) return;

        const itemId = btn.getAttribute('data-item-id');
        btn.disabled = true;

        try {
            const token = document.querySelector(
                'input[name="__RequestVerificationToken"]'
            )?.value;

            if (!token) {
                console.error('Anti-forgery token not found.');
                btn.disabled = false;
                return;
            }

            const res = await fetch(`/SavedCombo/QuickSave?itemId=${encodeURIComponent(itemId)}`, {
                method: 'POST',
                headers: {
                    'RequestVerificationToken': token
                }
            });
            
            if (res.status === 401) {
                btn.disabled = false;
                const data = await res.json();
                window.location.href = data.redirectUrl || `/Account/Login?saveItemId=${itemId}`;
                return;
            }

            if (res.ok) {
                btn.textContent = 'Saved!';
                await loadSavedMeals();
            } else {
                btn.disabled = false;
                const err = await res.json().catch(() => null);
                if (err && err.message) alert(err.message);
            }
        } catch (err) {
            console.error(err);
            btn.disabled = false;
        }
    });
}



// Generate 5 Combo Meals
const generateCombosBtn = document.getElementById('generateCombosBtn');

if (generateCombosBtn && resultList) {
    generateCombosBtn.addEventListener('click', async () => {

        const budget = parseFloat(numberInput.value) || 20;
        const comboMode = document.getElementById('comboMode')?.value || 'any';

        const activeFilters = Array.from(
            document.querySelectorAll('.filterBtn.active')
        )
            .map(btn => btn.dataset.filter)
            .join(',');

        if (!activeFilters) {
            resultList.innerHTML =
                '<p>Please select at least one food category first.</p>';
            return;
        }

        generateCombosBtn.disabled = true;
        generateCombosBtn.textContent = 'Generating...';

        resultList.innerHTML = '<p>Generating your combo meals...</p>';

        try {
            const url = `/Home/GenerateCombos?budget=${encodeURIComponent(budget)}&categories=${encodeURIComponent(activeFilters)}&mode=${encodeURIComponent(comboMode)}`;

            const res = await fetch(url);

            if (!res.ok) {
                throw new Error(`HTTP ${res.status}`);
            }

            const data = await res.json();

            clearStallHighlights();

            if (matchCountText) {
                matchCountText.textContent =
                    `${data.totalCombos} generated combos for ₱${budget.toFixed(2)}`;
            }

            if (!data.combos || data.combos.length === 0) {
                resultList.innerHTML = `<p>${escapeHtml(data.message)}</p>`;
                return;
            }

            // Highlight every stall included in the generated combos
            const highlightedStalls = new Set();

            data.combos.forEach(combo => {
                (combo.stalls || []).forEach(stall => {
                    highlightedStalls.add(String(stall.stallId));
                });
            });

            highlightedStalls.forEach(stallId => {
                document.querySelectorAll(
                    `.mapCanvas svg [data-stall-id="${stallId}"]`
                ).forEach(el => {
                    el.classList.add('stall-matched');
                });
            });

            // Display generated combos
            resultList.innerHTML = data.combos.map(combo => {

                const stallNames = (combo.stalls || [])
                    .map(stall =>
                        `Stall ${escapeHtml(stall.stallNumber)} — ${escapeHtml(stall.stallName)}`
                    )
                    .join('<br>');

                const isMixed = combo.comboType === 'Mixed Stalls';

                return `
                    <div class="stall-result-card"
                        style="border:1px solid #ddd; border-radius:10px; padding:12px; margin-bottom:12px; background:#fff;">

                        <div style="display:flex; justify-content:space-between; gap:8px; margin-bottom:10px;">
                            <strong>${escapeHtml(combo.comboName)}</strong>
                            <strong>₱${Number(combo.totalCost).toFixed(2)}</strong>
                        </div>

                        <small style="display:block; margin-bottom:8px; color:${isMixed ? '#0d6efd' : '#198754'};">
                            ${escapeHtml(combo.comboType)}
                        </small>

                        <small style="color:#6c757d; display:block; margin-bottom:10px;">
                            ${stallNames}
                        </small>

                        <ul style="list-style:none; padding:0; margin:0;">
                            ${combo.items.map(item => `
                                <li style="display:flex; justify-content:space-between; gap:8px; padding:7px 0; border-top:1px solid #eee;">

                                    <div style="min-width:0; word-break:break-word;">
                                        <strong>${escapeHtml(item.name)}</strong>
                                        <small style="display:block; color:#6c757d;">
                                            ${escapeHtml(item.category)}
                                        </small>
                                    </div>

                                    <strong style="flex-shrink:0;">
                                        ₱${Number(item.price).toFixed(2)}
                                    </strong>

                                </li>
                            `).join('')}
                        </ul>

                        <div style="border-top:1px solid #ddd; padding-top:8px; margin-top:8px; display:flex; justify-content:space-between;">
                            <strong>Total Cost</strong>
                            <strong>₱${Number(combo.totalCost).toFixed(2)}</strong>
                        </div>

                        <div style="margin-top:12px; text-align:right;">
                            <button type="button"
                                    class="saveGeneratedComboBtn btn-maroon"
                                    data-combo-name="${escapeHtml(combo.comboName)}"
                                    data-item-ids="${combo.items.map(item => item.itemId).join(',')}"
                                    style="padding:7px 14px; cursor:pointer;">
                                Save Combo
                            </button>
                        </div>

                    </div>
                `;
            }).join('');

        } catch (err) {
            console.error('Combo generation error:', err);

            resultList.innerHTML =
                '<p>Something went wrong generating your combos.</p>';

            clearStallHighlights();

        } finally {
            generateCombosBtn.disabled = false;
            generateCombosBtn.innerHTML = 'Generate 5 Combos &rarr;';
        }
    });
}

// Save an entire generated combo
if (resultList) {
    resultList.addEventListener('click', async (e) => {
        const btn = e.target.closest('.saveGeneratedComboBtn');

        if (!btn) return;

        const token = document.querySelector(
            'input[name="__RequestVerificationToken"]'
        )?.value;

        if (!token) {
            alert('Security token not found. Please refresh the page.');
            return;
        }

        const itemIds = btn.dataset.itemIds
            .split(',')
            .map(id => Number(id))
            .filter(id => id > 0);

        if (itemIds.length < 2) {
            alert('This combo does not contain enough items.');
            return;
        }

        btn.disabled = true;
        btn.textContent = 'Saving...';

        try {
            const body = new URLSearchParams();

            body.append('comboName', btn.dataset.comboName);

            itemIds.forEach(id => {
                body.append('itemIds', id);
            });

            const res = await fetch('/SavedCombo/SaveGeneratedCombo', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded',
                    'RequestVerificationToken': token
                },
                body: body.toString()
            });

            if (res.status === 401) {
                const data = await res.json();
                window.location.href =
                    data.redirectUrl || '/Account/Login';
                return;
            }

            const data = await res.json();

            if (!res.ok || !data.success) {
                throw new Error(data.message || 'Unable to save combo.');
            }

            btn.textContent = 'Saved!';
            await loadSavedMeals();

        } catch (err) {
            console.error('Save generated combo error:', err);
            alert(err.message || 'Something went wrong while saving.');

            btn.disabled = false;
            btn.textContent = 'Save Combo';
        }
    });
}

async function loadSavedMeals() {
    if (!savedMealsContainer) return;

    try {
        const res = await fetch('/SavedCombo/MySavedJson');
        const data = await res.json();

        if (!data.isAuthenticated) {
            savedMealsContainer.innerHTML = '<p>Log in when saving a meal to view your saved combos.</p>';
            return;
        }

        if (!data.combos || data.combos.length === 0) {
            savedMealsContainer.innerHTML = '<p>Nothing saved yet!</p>';
            return;
        }

        savedMealsContainer.innerHTML = data.combos.map(c => `
            <div style="display:flex; justify-content:space-between; align-items:center; padding:6px 0; border-bottom:1px solid #eee;">
                <div style="min-width:0; word-break:break-word;">
                    <strong>${escapeHtml(c.comboName)}</strong>
                    <div style="font-size:0.85rem; color:#198754;">₱${Number(c.totalCost).toFixed(2)}</div>
                </div>
                <div style="display:flex; gap:6px; flex-shrink:0;">
                    <a href="/SavedCombo/Edit/${c.comboId}" class="btn-edit-soft">Edit</a>
                    <a href="/SavedCombo/Delete/${c.comboId}" class="btn-delete-soft">Delete</a>
                </div>
            </div>
        `).join('') + '<div style="margin-top:8px;"><a href="/SavedCombo/Index" class="btn-maroon" style="display:inline-block; text-decoration:none;">Manage All Saved Combos →</a></div>';
    } catch (err) {
        console.error(err);
    }
}

loadSavedMeals();

window.addEventListener('pageshow', () => {
    document.querySelectorAll('.saveMealBtn').forEach(btn => {
        if (btn.textContent.trim() === 'Save') {
            btn.disabled = false;
        }
    });
});

// --- Map Stall Hover Tooltip ---
const stallLookupById = {};

const mapTooltip = document.createElement('div');
mapTooltip.className = 'map-stall-tooltip';
document.body.appendChild(mapTooltip);

async function loadStallNames() {
    try {
        const res = await fetch('/Home/GetAllStalls');
        if (!res.ok) return;
        const stalls = await res.json();

        // Group database stalls by StallNumber first
        const stallsByNumber = {};
        stalls.forEach(s => {
            if (!s.stallId) return;
            stallLookupById[String(s.stallId)] = s;

            const numKey = String(s.stallNumber).trim().toLowerCase();
            if (!stallsByNumber[numKey]) stallsByNumber[numKey] = [];
            stallsByNumber[numKey].push(s);
        });

        // Bind database stalls to SVG rectangles
        Object.entries(stallsByNumber).forEach(([numKey, group]) => {
            const matchingRects = document.querySelectorAll(`.mapCanvas svg .stall-${numKey}`);

            if (group.length === 1) {
                // Single brand occupies all squares with this stall number (e.g., Stall 24)
                matchingRects.forEach(rect => {
                    rect.setAttribute('data-stall-id', String(group[0].stallId));
                });
            } else {
                // Multiple brands share this stall number (e.g., Stall 9, 10, 17, 25, 27)
                group.forEach((s, idx) => {
                    if (matchingRects[idx]) {
                        matchingRects[idx].setAttribute('data-stall-id', String(s.stallId));
                    }
                });
            }
        });
    } catch (err) {
        console.error('Could not load stall names:', err);
    }
}
loadStallNames();

const mapSvg = document.querySelector('.mapCanvas svg');
if (mapSvg) {
    mapSvg.addEventListener('mouseover', (e) => {
        const stallEl = e.target.closest('[class^="stall-"]');
        if (!stallEl) return;

        const stallId = stallEl.getAttribute('data-stall-id');
        const info = stallId ? stallLookupById[stallId] : null;

        if (info) {
            const closedTag = !info.isOpen ? ' <small style="color:#ffb3b3;">(Closed)</small>' : '';
            mapTooltip.innerHTML = `<span>Stall ${escapeHtml(info.stallNumber)}</span> — ${escapeHtml(info.stallName)}${closedTag}`;
        } else {
            const stallClass = Array.from(stallEl.classList).find(c => c.startsWith('stall-') && c !== 'stall-matched');
            const num = stallClass ? stallClass.replace('stall-', '') : '?';
            mapTooltip.innerHTML = `<span>Stall ${num}</span> — Available Slot`;
        }

        mapTooltip.classList.add('visible');
    });

    mapSvg.addEventListener('mousemove', (e) => {
        if (!mapTooltip.classList.contains('visible')) return;
        mapTooltip.style.left = `${e.clientX}px`;
        mapTooltip.style.top = `${e.clientY}px`;
    });

    mapSvg.addEventListener('mouseout', (e) => {
        const stallEl = e.target.closest('[class^="stall-"]');
        if (stallEl) {
            mapTooltip.classList.remove('visible');
        }
    });
}