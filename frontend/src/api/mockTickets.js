const items = [
    { id: 1, number: 'A-101', title: 'Доступ к 1С', systemId: 2, description: 'Для работы с отчётностью', status: 'New' },
    { id: 2, number: 'A-102', title: 'Доступ к Jira', systemId: 1, description: 'Для ведения задач', status: 'InProgress' }
]

let nextId = 3

function delay(ms) {
    return new Promise(resolve => setTimeout(resolve, ms))
}

export async function mockGetTickets(force500 = false) {
    await delay(500)
    if (force500) return { ok: false, status: 500, data: null }
    return { ok: true, status: 200, data: items }
}

export async function mockCreateTicket(body, force500 = false) {
    await delay(500)
    if (force500) return { ok: false, status: 500, data: null }
    if (!body.title || body.title.trim().length < 5) {
        return { ok: false, status: 400, data: null }
    }
    const id = nextId++
    const item = {
        id,
        number: `A-${100 + id}`,
        title: body.title,
        systemId: body.systemId,
        description: body.description,
        status: 'New'
    }
    items.push(item)
    return { ok: true, status: 201, data: item }
}