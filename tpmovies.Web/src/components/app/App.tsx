import { useState } from 'react'
import heroImg from '../../assets/hero.png'
import reactLogo from '../../assets/react.svg'
import viteLogo from '../../assets/vite.svg'
import './App.css'
import Navbar from '../navbar/Navbar'

function App() {
  const [count, setCount] = useState(0)

  return (
    <div className='app'>
      <Navbar />
      <h1>
        T-P Movies
      </h1>
    </div>
  )
}

export default App
