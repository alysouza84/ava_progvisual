import { useEffect, useState } from "react";
import axios from "axios";
import Pessoa from "../../models/Pessoa";

function ListarPessoas(){
    const [pessoas, setPessoas] = useState<Pessoa[]>([]);

    useEffect(() => {
        listar();
    }, []);

    async function listar(){
        try {
            const resposta = await axios.get<Pessoa[]>("http://localhost:5000/api/imc/listar");
            setPessoas(resposta.data);
        } catch (error) {
      console.log("Erro na requisição: " + error);
        }
    }
    
    return (
        <div>
          <h1>Listar Pessoas</h1>
          <table>
            <thead>
              <tr>
                <th>#</th>
                <th>ID</th>
                <th>Nome</th>
                <th>Altura - metros</th>
                <th>Peso KG</th>
                <th>IMC</th>
                <th>Criado em</th>
              </tr>
            </thead>
            <tbody>
              {pessoas.map((pessoa) => (
                <tr key={pessoa.id}>
                  <td>{pessoa.id}</td>
                  <td>{pessoa.nome}</td>
                  <td>{pessoa.altura}</td>
                  <td>{pessoa.peso}</td>
                  <td>{pessoa.imc}</td>
                  <td>{pessoa.dataCriacao}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      );
}
