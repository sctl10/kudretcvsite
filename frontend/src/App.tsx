function App() {
  return (
    <div style={{ 
      display: 'flex', 
      flexDirection: 'column', 
      alignItems: 'center', 
      justifyContent: 'center', 
      height: '100vh',
      fontFamily: 'system-ui, sans-serif',
      background: 'linear-gradient(135deg, #1a2a6c, #b21f1f, #fdbb2d)',
      color: 'white'
    }}>
      <h1>Kudret CV Site</h1>
      <p>Yeni nesil CV ve Portfolio sitesi çok yakında burada!</p>
      <div style={{ 
        padding: '20px', 
        background: 'rgba(255, 255, 255, 0.1)', 
        borderRadius: '15px', 
        backdropFilter: 'blur(10px)',
        border: '1px solid rgba(255, 255, 255, 0.2)'
      }}>
        🚀 Azure & .NET 8 & React
      </div>
    </div>
  )
}

export default App
