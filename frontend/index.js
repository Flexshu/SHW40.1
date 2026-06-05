const url = `https://localhost:7111`

let editing_id = null

function get_students() {
    fetch(`${url}/api/students`)
        .then(r => r.json())
        .then(students => render_students(students))
        .catch(err => show_error(err))
}

function get_student_by_id(id) {
    fetch(`${url}/api/students/${id}`)
        .then(r => r.json())
        .then(student => render_students([student]))
        .catch(err => show_error(err))
}

function create_student(student) {
    fetch(`${url}/api/students`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(student)
    })
        .then(r => r.json())
        .then(() => get_students())
        .catch(err => show_error(err))
}

function update_student(id, student) {
    fetch(`${url}/api/students/${id}`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(student)
    })
        .then(r => r.json())
        .then(() => {
            cancel_edit()
            get_students()
        })
        .catch(err => show_error(err))
}

function delete_student(id) {
    fetch(`${url}/api/students/${id}`, {
        method: 'DELETE'
    })
        .then(() => get_students())
        .catch(err => show_error(err))
}

function submit_form() {
    const name = document.getElementById('input-name').value.trim()
    const email = document.getElementById('input-email').value.trim()

    if (!name || !email) return

    if (editing_id !== null) {
        update_student(editing_id, { name, email })
    } else {
        create_student({ name, email })
    }

    document.getElementById('input-name').value = ''
    document.getElementById('input-email').value = ''
}

function start_edit(id, name, email) {
    editing_id = id
    document.getElementById('input-name').value = name
    document.getElementById('input-email').value = email
    document.getElementById('btn-submit').textContent = 'Save'
    document.getElementById('btn-cancel').style.display = 'inline'
}

function cancel_edit() {
    editing_id = null
    document.getElementById('input-name').value = ''
    document.getElementById('input-email').value = ''
    document.getElementById('btn-submit').textContent = 'Add'
    document.getElementById('btn-cancel').style.display = 'none'
}

function search_by_id() {
    const id = document.getElementById('input-search-id').value.trim()
    if (!id) return
    get_student_by_id(id)
}

function render_students(students) {
    const container = document.getElementById('students')

    if (!students || students.length === 0) {
        container.innerHTML = '<p>No students found.</p>'
        return
    }

    const rows = students.map(s => `
        <tr>
            <td>${s.id}</td>
            <td>${s.name}</td>
            <td>${s.email}</td>
            <td>
                <button onclick="start_edit(${s.id}, '${s.name}', '${s.email}')">Edit</button>
                <button onclick="delete_student(${s.id})">Delete</button>
            </td>
        </tr>
    `).join('')

    container.innerHTML = `
        <table>
            <thead>
                <tr>
                    <th>ID</th>
                    <th>Name</th>
                    <th>Email</th>
                    <th>Actions</th>
                </tr>
            </thead>
            <tbody>${rows}</tbody>
        </table>
    `
}

function show_error(err) {
    const container = document.getElementById('students')
    container.innerHTML = `<p>Error: ${err.message}</p>`
}

get_students()