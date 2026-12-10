// THE INSIGHTS PAGE: a small dashboard built from the user's own applications.
// No chart library needed: the bars are plain <div>s whose width or height we calculate.
import { useApplications } from '../hooks/useApplications';
import { STATUSES } from '../types';
import type { ApplicationStatus } from '../types';

// Monday of the week that contains the given date (at midnight).
function startOfWeek(date: Date): Date {
  const start = new Date(date.getFullYear(), date.getMonth(), date.getDate());
  const daysSinceMonday = (start.getDay() + 6) % 7; // Sunday = 0 in JavaScript, so shift it
  start.setDate(start.getDate() - daysSinceMonday);
  return start;
}

// part / whole as a whole-number percentage. Safe when the whole is 0.
function percent(part: number, whole: number): number {
  return whole === 0 ? 0 : Math.round((100 * part) / whole);
}

export default function InsightsPage() {
  const { applications, loading, error } = useApplications();

  // How many applications are in each status.
  const countBy = (status: ApplicationStatus) => applications.filter((a) => a.status === status).length;

  const total = applications.length;
  const sent = total - countBy('Wishlist'); // everything past the wishlist has been sent
  const interviewing = countBy('Interview') + countBy('Offer');
  const heardBack = interviewing + countBy('Rejected'); // any answer counts, even a "no"

  // The last 8 weeks, oldest first, with how many applications were sent in each.
  const weeks = Array.from({ length: 8 }, (_, index) => {
    const start = startOfWeek(new Date());
    start.setDate(start.getDate() - (7 - index) * 7);
    const end = new Date(start);
    end.setDate(end.getDate() + 7);

    const count = applications.filter((a) => {
      if (!a.dateApplied) return false;
      const applied = new Date(a.dateApplied);
      return applied >= start && applied < end;
    }).length;

    return {
      label: start.toLocaleDateString(undefined, { day: 'numeric', month: 'short' }),
      count,
    };
  });

  const busiestWeek = Math.max(...weeks.map((week) => week.count), 0);

  return (
    <div className="page">
      <main className="insights">
        <h1 className="page-title">Insights</h1>

        {error && (
          <div className="error" role="alert">
            {error}
          </div>
        )}

        {loading ? (
          <p className="muted">Loading your applications...</p>
        ) : total === 0 ? (
          <p className="muted">Add some applications and your numbers will appear here.</p>
        ) : (
          <>
            {/* The four headline numbers. */}
            <div className="kpis">
              <div className="kpi">
                <span className="kpi-value">{total}</span>
                <span className="kpi-label">Jobs tracked</span>
              </div>
              <div className="kpi">
                <span className="kpi-value">{sent}</span>
                <span className="kpi-label">Applications sent</span>
              </div>
              <div className="kpi">
                <span className="kpi-value">{percent(heardBack, sent)}%</span>
                <span className="kpi-label">Heard back (any answer)</span>
              </div>
              <div className="kpi">
                <span className="kpi-value">{percent(interviewing, sent)}%</span>
                <span className="kpi-label">Reached an interview</span>
              </div>
            </div>

            <div className="insight-grid">
              <section className="insight-card">
                <h2>Applications by status</h2>
                <div className="bars">
                  {STATUSES.map((status) => {
                    const count = countBy(status);
                    return (
                      <div className="bar-row" key={status}>
                        <span className="bar-label">{status}</span>
                        <div className="bar-track">
                          <div className={`bar-fill bar-${status}`} style={{ width: `${percent(count, total)}%` }} />
                        </div>
                        <span className="bar-value">{count}</span>
                      </div>
                    );
                  })}
                </div>
              </section>

              <section className="insight-card">
                <h2>Applications sent per week</h2>
                <div className="week-chart">
                  {weeks.map((week) => (
                    <div className="week" key={week.label}>
                      <span className="week-count">{week.count}</span>
                      <div className="week-bar-area">
                        <div
                          className="week-bar"
                          style={{ height: `${busiestWeek === 0 ? 0 : (week.count / busiestWeek) * 100}%` }}
                        />
                      </div>
                      <span className="week-label">{week.label}</span>
                    </div>
                  ))}
                </div>
                <p className="muted legend">Weeks start on Monday. Based on each job&apos;s &quot;date applied&quot;.</p>
              </section>
            </div>
          </>
        )}
      </main>
    </div>
  );
}