const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export async function login(login, password) {
    let res
    try {
        res = await fetch(`${baseUrl}/api/auth/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ login, password })
        })
    } catch (e) {
        throw new Error('Нет связи с сервером')
    }

    if (!res.ok) throw new Error('Неверный логин или пароль')

    const data = await res.json()
    localStorage.setItem('token', data.token)
    localStorage.setItem('user', JSON.stringify(data.user))
    return data
}