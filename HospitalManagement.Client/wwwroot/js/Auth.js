// ── Toggle password visibility ──
function togglePass(inputId, icon) {
    const input = document.getElementById(inputId);
    const isPassword = input.type === 'password';
    input.type = isPassword ? 'text' : 'password';
    icon.className = (isPassword ? 'ti ti-eye-off' : 'ti ti-eye') + ' input-suffix-icon';
}

// ── Password strength checker ──
function checkStrength(value) {
    const fill = document.getElementById('str-fill');
    const label = document.getElementById('str-label');
    if (!fill || !label) return;

    let score = 0;
    if (value.length >= 8) score++;
    if (/[A-Z]/.test(value)) score++;
    if (/[0-9]/.test(value)) score++;
    if (/[^A-Za-z0-9]/.test(value)) score++;

    const levels = [
        { pct: '0%', color: '', text: '' },
        { pct: '25%', color: '#E24B4A', text: 'Weak' },
        { pct: '50%', color: '#FAC775', text: 'Fair' },
        { pct: '75%', color: '#378ADD', text: 'Good' },
        { pct: '100%', color: '#3B6D11', text: 'Strong' },
    ];

    fill.style.width = levels[score].pct;
    fill.style.background = levels[score].color;
    label.textContent = levels[score].text;
    label.style.color = levels[score].color;
}
// SweetAlert2 global function for showing alerts
window.showAlert = function (icon, title, message) {
    Swal.fire({
        icon: icon,           // 'success' | 'error' | 'warning' | 'info'
        title: title,
        text: message,
        confirmButtonColor: '#185FA5',
        borderRadius: '12px',
        timer: icon === 'success' ? 2000 : undefined,
        timerProgressBar: icon === 'success',
        showConfirmButton: icon !== 'success'
    });
};