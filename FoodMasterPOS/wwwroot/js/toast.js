const notifications = document.querySelector('.notifications');

function createToast(type, icon, title, text) {
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    toast.innerHTML = `
        <i class="${icon}"></i>
        <div class="content">
            <div class="title">${title}</div>
            <span>${text}</span>
        </div>
        <i class="fa-solid fa-xmark" onclick="this.parentElement.remove()"></i>
    `;
    notifications.appendChild(toast);

    setTimeout(() => toast.remove(), 5000);
}

// Buttons
document.getElementById('success').onclick = () =>
    createToast('success', 'fa-solid fa-circle-check', 'Success', 'This is a success toast.');

document.getElementById('error').onclick = () =>
    createToast('error', 'fa-solid fa-circle-exclamation', 'Error', 'This is an error toast.');

document.getElementById('warning').onclick = () =>
    createToast('warning', 'fa-solid fa-triangle-exclamation', 'Warning', 'This is a warning toast.');

document.getElementById('info').onclick = () =>
    createToast('info', 'fa-solid fa-circle-info', 'Info', 'This is an info toast.');
