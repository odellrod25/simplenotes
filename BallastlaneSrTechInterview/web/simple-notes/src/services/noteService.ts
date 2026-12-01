import { API_URL } from "./authService";

export interface Note {
  id: string;
  noteTitle: string;
  noteContent: string;
  creationDate: Date;
}

export const noteService = {
  async getAllNotes(signal?: AbortSignal): Promise<Note[]> {
    const response = await fetch(`${API_URL}/notes`, {
      method: "GET",
      credentials: "include",
      signal,
      headers: {
        "Content-Type": "application/json",
      },
    });

    if (response.status === 401) {
      throw new Error("Unauthorized. Please log in again.");
    }

    if (!response.ok) {
      throw new Error("Failed to fetch notes.");
    }

    return response.json();
  },
  async deleteNote(id: string): Promise<Note[]> {
    const response = await fetch(`${API_URL}/notes/${id}`, {
      method: "DELETE",
      credentials: "include",
    });

    if (!response.ok) {
      throw new Error("Failed to delete note.");
    }
    return response.json();
  },
};
