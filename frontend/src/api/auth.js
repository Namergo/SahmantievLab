const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

async function handleResponse(response) {
  const data = await response.json().catch(() => ({}))

  if (!response.ok) {
    const error = new Error(data.message || `HTTP ${response.status}`)
    error.status = response.status
    throw error
  }

  return data
}

export async function loginUser(login, password) {
  const response = await fetch(`${baseUrl}/api/auth/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    credentials: 'include',
    body: JSON.stringify({ login, password })
  })

  return handleResponse(response)
}

export async function getCurrentUser() {
  const response = await fetch(`${baseUrl}/api/auth/me`, {
    credentials: 'include'
  })

  const user = await handleResponse(response)

  return {
    ...user,
    id: Number(user.id)
  }
}

export async function logoutUser() {
  const response = await fetch(`${baseUrl}/api/auth/logout`, {
    method: 'POST',
    credentials: 'include'
  })

  return handleResponse(response)
}