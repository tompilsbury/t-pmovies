import { FaSearch } from 'react-icons/fa'

import './Search.css'

type SearchProps = {
    fontSize: number;
}

function Search({fontSize}: SearchProps) {
  return (
    <div className='search'>
        <FaSearch id='search-icon' size={`${fontSize}rem`} />
        <input placeholder='Search movies...' type='text' style={{fontSize: `${fontSize}rem`}}/>
    </div>
  )
}

export default Search