import { useEffect, useState } from "react";
import axios from "axios";
import Pessoa from "../../models/Pessoa";

function Alterar(){
    const [pessoas, setPessoas] = useState<Pessoa[]>([]);
    
    useEffect(() => {
        listar();
    }, []);

    async function listar(){}

}