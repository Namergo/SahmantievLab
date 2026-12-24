const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

async function handleResponse(response) {
  const body = await response.json().catch(() => ({}))

  if (!response.ok) {
    const error = new Error(body.message || `HTTP ${response.status}`)
    error.status = response.status
    throw error
  }

  return body
}

export async function getRequests() {
  const response = await fetch(`${baseUrl}/api/analysis-requests`, {
    credentials: 'include'
  })

  return handleResponse(response)
}

export async function createRequest(body) {
  const response = await fetch(`${baseUrl}/api/analysis-requests`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    credentials: 'include',
    body: JSON.stringify(body)
  })

  return handleResponse(response)
}

export async function assignAnalyst(requestId, assigneeUserId) {
  const response = await fetch(
    `${baseUrl}/api/analysis-requests/${requestId}/assignee`,
    {
      method: 'PATCH',
      headers: {
        'Content-Type': 'application/json'
      },
      credentials: 'include',
      body: JSON.stringify({ assigneeUserId })
    }
  )

  return handleResponse(response)
}

export async function changeRequestStatus(requestId, status) {
  const response = await fetch(
    `${baseUrl}/api/analysis-requests/${requestId}/status`,
    {
      method: 'PATCH',
      headers: {
        'Content-Type': 'application/json'
      },
      credentials: 'include',
      body: JSON.stringify({ status })
    }
  )

  return handleResponse(response)
}