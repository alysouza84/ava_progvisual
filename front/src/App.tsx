import { BrowserRouter, Link, Route, Routes } from "react-router-dom";
import Listar from "./pages/imc/Listar";


function App() {
    return (
    <BrowserRouter>
      <nav>
        <ul>
          <li><Link to="/pages/imc/listar">Listar</Link></li>
        </ul>
      </nav>
      <Routes>
        <Route path="/" element={<Listar />} />
      </Routes>
    </BrowserRouter>    
  );
}

export default App;