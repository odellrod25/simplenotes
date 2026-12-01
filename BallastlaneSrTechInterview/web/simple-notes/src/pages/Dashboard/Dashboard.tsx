import { useEffect, useState } from "react";
import { noteService, type Note } from "../../services/noteService";
import "./Dashboard.css";
import { authService } from "../../services/authService";
import { useNavigate } from "react-router-dom";

export const Dashboard: React.FC = () => {
  const [notes, setNotes] = useState<Note[]>([]);
  const navigate = useNavigate();

  const handleLogout = async () => {
    try {
      await authService.logout();
      navigate("/login");
    } catch (err) {
      console.error("Logout failed:", err);
    }
  };

  const handleDeleteNote = async (id: string) => {
    const confirmed = window.confirm(
      "Are you sure you want to delete this note?",
    );
    if (!confirmed) return;

    try {
      const notDeletedNotes = await noteService.deleteNote(id);
      setNotes(
        Array.isArray(notDeletedNotes) ? notDeletedNotes : ([] as Note[]),
      );
    } catch (err) {
      console.error("Delete failed:", err);
    }
  };

  const startOfToday = new Date();
  startOfToday.setHours(0, 0, 0, 0);

  interface NoteCounts {
    newCount: number;
    oldCount: number;
    total: number;
  }

  const countNotesByDate = (notes: Note[]): NoteCounts => {
    const startOfToday = new Date();
    startOfToday.setHours(0, 0, 0, 0);

    return notes.reduce<NoteCounts>(
      (acc, note) => {
        if (new Date(note.creationDate) >= startOfToday) {
          acc.newCount++;
        } else {
          acc.oldCount++;
        }
        acc.total++;
        return acc;
      },
      { newCount: 0, oldCount: 0, total: 0 },
    );
  };

  useEffect(() => {
    noteService
      .getAllNotes()
      .then((data) => {
        setNotes(Array.isArray(data) ? data : ([] as Note[]));
      })
      .catch((err) => {
        if (err.name !== "AbortError") {
          console.error(err);
        }
      });
  }, [notes]);
  return (
    <div className="dashboard">
      <nav className="navbar">
        <div className="navbar-brand">Notes Dashboard</div>
        <button type="button" onClick={handleLogout} className="logout-btn">
          Logout
        </button>
      </nav>
      <div className="statistics">
        <div className="note-jumbo">
          <div className="number">{countNotesByDate(notes).newCount}</div>
          <span>New Notes</span>
        </div>
        <div className="note-jumbo">
          <div className="number">{countNotesByDate(notes).oldCount}</div>
          <span>Older Notes</span>
        </div>
        <div className="note-jumbo">
          <div className="number">{countNotesByDate(notes).total}</div>
          <span>Total</span>
        </div>
      </div>
      <div className="active-notes">
        <h2>Active Notes</h2>
        <div className="note-container">
          {notes.map((note) => (
            <div role="button" className="note-card">
              <div className="note-title">{note.noteTitle}</div>
              <div className="note-content">{note.noteContent}</div>

              <div className="note-footer">
                <div className="note-date">
                  {new Date(note.creationDate).toLocaleString("en-US", {
                    dateStyle: "medium",
                    timeStyle: "short",
                  })}
                </div>
                <button
                  type="button"
                  className="delete-btn"
                  onClick={(e) => {
                    e.stopPropagation(); // Prevents opening the view modal
                    handleDeleteNote(note.id);
                  }}
                >
                  Delete
                </button>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
};
