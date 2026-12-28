import { ref } from 'vue'

export const items = ref([
    { id: 1, number: 'A-101', title: 'Доступ к 1С', systemId: 2, status: 'New' },
    { id: 2, number: 'A-102', title: 'Доступ к Jira', systemId: 1, status: 'InProgress' }
])

let nextId = 3

export function addItem(title, systemId, description) {
    const id = nextId++
    items.value.push({
        id,
        number: `TMP-${id}`,
        title,
        systemId,
        description,
        status: 'New'
    })
}