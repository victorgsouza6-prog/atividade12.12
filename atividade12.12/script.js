function calcularIMC() {
    let peso = parseFloat(document.getElementById("peso").value);
    let altura = parseFloat(document.getElementById("altura").value);
    let resultado = document.getElementById("resultado");

    // Verificação de erros
    if (!peso || peso <= 0) {
        resultado.innerHTML = "Por favor, digite um peso válido.";
        resultado.style.color = "red";
        return;
    }

    if (!altura || altura <= 0) {
        resultado.innerHTML = "Por favor, digite uma altura válida.";
        resultado.style.color = "red";
        return;
    }

    // Cálculo do IMC
    let imc = peso / (altura * altura);
    let classificacao = "";

    if (imc < 18.5) {
        classificacao = "Abaixo do peso";
    } else if (imc < 24.9) {
        classificacao = "Peso normal";
    } else if (imc < 29.9) {
        classificacao = "Sobrepeso";
    } else {
        classificacao = "Obesidade";
    }

    resultado.style.color = "black";
    resultado.innerHTML = `Seu IMC é <strong>${imc.toFixed(2)}</strong> (${classificacao})`;
}
