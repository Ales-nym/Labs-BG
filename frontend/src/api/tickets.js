import { mockGetTickets, mockCreateTicket } from './mockTickets'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'
const USE_MOCK = import.meta.env.VITE_USE_MOCK === 'true'

async function doFetch(url, options) {
    try {
        return await fetch(url, options)
    } catch (e) {
        throw new Error('Нет связи с сервером')
    }
}

export async function getTickets() {
    if (USE_MOCK) {
        const res = await mockGetTickets()
        if (!res.ok) throw new Error('Не удалось загрузить список')
        return res.data
    }

    const response = await doFetch(`${baseUrl}/api/requests`, {
        headers: { 'Authorization': `Bearer ${localStorage.getItem('token') || ''}` }
    })

    if (!response.ok) {
        if (response.status === 401) throw new Error('Требуется вход')
        throw new Error('Сервер не смог загрузить список')
    }
    return await response.json()
}

export async function createTicket(body) {
    if (USE_MOCK) {
        const res = await mockCreateTicket(body)
        if (!res.ok) {
            if (res.status === 400) throw new Error('Проверьте поля')
            throw new Error('Сервер не смог обработать запрос')
        }
        return res.data
    }

    const response = await doFetch(`${baseUrl}/api/requests`, {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${localStorage.getItem('token') || ''}`
        },
        body: JSON.stringify(body)
    })

    if (!response.ok) {
        if (response.status === 400) throw new Error('Проверьте поля')
        if (response.status === 401) throw new Error('Требуется вход')
        if (response.status === 403) throw new Error('Недостаточно прав')
        throw new Error('Сервер не смог обработать запрос')
    }
    return await response.json()
}

export async function getAdmins() {
    const response = await doFetch(`${baseUrl}/api/users/admins`, {
        headers: { 'Authorization': `Bearer ${localStorage.getItem('token') || ''}` }
    })
    if (!response.ok) throw new Error('Не удалось загрузить пользователей')
    return await response.json()
}

export async function assignExecutor(id, executorId) {
    const response = await doFetch(`${baseUrl}/api/requests/${id}/executor`, {
        method: 'PATCH',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${localStorage.getItem('token') || ''}`
        },
        body: JSON.stringify({ executorId })
    })
    if (!response.ok) {
        if (response.status === 403) throw new Error('Недостаточно прав')
        throw new Error('Не удалось назначить исполнителя')
    }
    return await response.json()
}

export async function changeStatus(id, status) {
    const response = await doFetch(`${baseUrl}/api/requests/${id}/status`, {
        method: 'PATCH',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${localStorage.getItem('token') || ''}`
        },
        body: JSON.stringify({ status })
    })
    if (!response.ok) {
        if (response.status === 400) throw new Error('Недопустимый статус')
        if (response.status === 403) throw new Error('Недостаточно прав')
        if (response.status === 409) throw new Error('Нельзя перевести в работу без исполнителя')
        throw new Error('Сервер не смог обработать запрос')
    }
    return await response.json()
}

export async function getSystems() {
    const response = await fetch(`${baseUrl}/api/systems`)
    if (!response.ok) throw new Error('Не удалось загрузить системы')
    return await response.json()
}