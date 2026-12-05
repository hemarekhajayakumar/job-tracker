import { STATUSES } from '../statuses.js'
import {useState} from 'react'
import {api} from '../api.js'

// One card on the board. It receives its data and actions from BoardPage through props.
export default function JobCard({ job, onEdit, onDelete, onMove }) {
  // Adding T00:00 makes the browser read the date in local time, not UTC.
  const appliedOn = new Date(job.appliedOn + 'T00:00').toLocaleDateString(undefined, {
    day: 'numeric', month: 'short', year: 'numeric',
  })

  const [interviews, setInterviews] = useState(null)   // null = not loaded yet
  const [open, setOpen] = useState(false)             // blank A: closed at the start

  async function toggleInterviews() {
    if (!open && interviews === null) {
      const data = await api.getInterviews(job.id)      // blank B: this card's job id
      setInterviews(data)
    }
    setOpen(!open)                                     // blank C: flip open/closed
  }

  return (
    <article
      className="card"
      draggable
      onDragStart={(e) => e.dataTransfer.setData('text/plain', String(job.id))}
    >
      <h3>{job.role}</h3>
      <p className="company">{job.company}</p>
      <p className="meta">
        {job.location && <span>{job.location} · </span>}
        Applied {appliedOn}
      </p>
      {job.notes && <p className="notes">{job.notes}</p>}

      <div className="card-actions">
        <select
          aria-label="Change status"
          value={job.status}
          onChange={(e) => onMove(e.target.value)}
        >
          {STATUSES.map((status) => <option key={status}>{status}</option>)}
        </select>
        {job.jobUrl && <a href={job.jobUrl} target="_blank" rel="noreferrer">Link</a>}
        <button className="link" onClick={onEdit}>Edit</button>
        <button className="link danger" onClick={onDelete}>Delete</button>
      </div>

      <button className="link" onClick={toggleInterviews}>                {/* blank A */}
        {open ? 'Hide interviews' : 'Show interviews'}
      </button>

      {open && interviews && (
        interviews.length === 0
          ? <p className="meta">No interviews yet</p>
          : <ul className="meta">
              {interviews.map((iv) => (
                <li key={iv.id}>                                 {/* blank B */}
                  {iv.round} · {new Date(iv.scheduledAt).toLocaleDateString()} · {iv.status}   {/* blank C: its status */}
                </li>
              ))}
            </ul>
      )}
    </article>
  )
}
