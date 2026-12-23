import penguinImg from '../../assets/penguin300.png'
import Search from '../search/Search'

import './Navbar.css'

function Navbar() {
  return (
    <div className='navbar'>
        <div className="navbar-left">
            <a href='/' className='logo'>
                <img src={penguinImg} width={80}/>
                <p>
                    T-P Movies
                </p>
            </a>
            <a href='/'>
                To Watch
            </a>
            <a href='/'>
                Watched
            </a>
        </div>
        <div className="navbar-right">
            <Search fontSize={1.5}/>
        </div>
    </div>
  )
}

export default Navbar