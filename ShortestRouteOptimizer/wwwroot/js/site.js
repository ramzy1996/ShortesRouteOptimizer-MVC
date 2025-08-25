function clearForm() {
    const selects = document.querySelectorAll('select.form-control');
    document.getElementById('fromNode').value = '';
    document.getElementById('toNode').value = '';
    document.getElementById('imageSection').style.display = 'flex';
    document.getElementById('resultSection').style.display = 'none';

    selects.forEach(select => {
        select.classList.remove('has-selection');
    });
}

document.addEventListener('DOMContentLoaded', function () {
    const selects = document.querySelectorAll('select.form-control')

    selects.forEach(select => {
        handleSelectChange(select)

        select.addEventListener('change', function () {
            handleSelectChange(this)
        });

        select.addEventListener('focus', function () {
            handleSelectChange(this)
        });
    });
});

function handleSelectChange(selectElement) {
    if (selectElement.value && selectElement.value !== "") {
        selectElement.classList.add('has-selection');
    } else {
        selectElement.classList.remove('has-selection');
    }
}