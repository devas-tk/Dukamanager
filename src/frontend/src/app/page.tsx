export default function HomePage() {
  return (
    <main className="page-shell">
      <section className="welcome-panel" aria-labelledby="welcome-title">
        <p className="eyebrow">RETAIL OPERATIONS</p>
        <h1 id="welcome-title">Dukamanager</h1>
        <p className="intro">
          A clearer view of your shop, stock and daily operations.
        </p>
        <div className="status-row">
          <span className="status-dot" aria-hidden="true" />
          <span>Application foundation is running</span>
        </div>
        <p className="footnote">
          Your workspace will appear here as the first development milestone progresses.
        </p>
      </section>
    </main>
  );
}
