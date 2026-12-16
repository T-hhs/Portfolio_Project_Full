import { apiRequest } from "./client.js";

export function getBlogs(signal) {
  return apiRequest("/blogs/get", { signal });
}

export function getBlog(id, signal) {
  return apiRequest(`/blogs/get/${id}`, { signal });
}

export function createBlog(movie) {
  return apiRequest("/blogs/create", {
    method: "POST",
    body: movie
  });
}

export function updateBlog(id, movie) {
  return apiRequest(`/blogs/update/${id}`, {
    method: "PUT",
    body: movie
  });
}

export function deleteBlog(id) {
  return apiRequest(`/blogs/delete/${id}`, { method: "DELETE" });
}
