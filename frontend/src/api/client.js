// Bewaar naast de fouttekst ook de HTTP-status en eventuele fouten per veld.
export class ApiError extends Error {
  constructor(message, status, errors = {}) {
    super(message);
    this.name = "ApiError";
    this.status = status;
    this.errors = errors;
  }
}

export async function apiRequest(path, { body, ...options } = {}) {
  const headers = { ...options.headers };
  

  if (body !== undefined && headers["Content-Type"] === undefined) {
    headers["Content-Type"] = "application/json";
  }

  const request = {
    ...options,
    credentials: "include",
    headers
  };

  if (body !== undefined) {
    request.body = JSON.stringify(body);
  }
  
  const result = await fetch(`${path}`, request);

  
  if (!result.ok) {
    const details = await result.json().catch(() => ({}));
    const messages = {
      400: "Controleer de invoer.",
      401: "Niet ingelogd.",
      403: "Onvoldoende rechten.",
      404: "Niet gevonden.",
      409: "Dit bestaat al."
    };
    const message = details.message ?? messages[result.status] ?? `HTTP ${result.status}`;
    throw new ApiError(message, result.status, details.errors);
  }
  
  if (result.status === 204) {
    return null;
  }
  return result.json();
}
