import { apiRequest } from "./client.js";

export function getProjects(signal) {
  return apiRequest("/projects/get", { signal });
}

export function getProject(id, signal) {
  return apiRequest(`/projects/get/${id}`, { signal });
}

export function createProject(movie) {
  return apiRequest("/projects/create", {
    method: "POST",
    body: movie
  });
}

export function updateProject(id, movie) {
  return apiRequest(`/projects/update/${id}`, {
    method: "PUT",
    body: movie
  });
}

export function deleteProject(id) {
  return apiRequest(`/projects/delete/${id}`, { method: "DELETE" });
}
