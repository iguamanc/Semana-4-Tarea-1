

window.addEventListener('load', function () {
    const table = document.querySelector('.table-recaudacionAR')
    const form = document.forms['form-recaudacionAR']
    const ahora = new Date();

    if (form) {
        //valores por defecto
        form['Estado'].options[1].selected = true
        form['Create_At'].value = ahora.toISOString().slice(0, 16) //date({ format: 'dd/mm/aaaa hh:mm' })
        form['Update_At'].value = ahora.toISOString().slice(0, 16)

        //add eventos
        form['CatastroBienesModelId'].addEventListener('change', (e) => {
            e.preventDefault()

            if (e.target.value.length == 0) return false
            getCliente(e.target.value)

        }, false)
    }

    if (table) {
        let tbody = table.tBodies[0]

        tbody.addEventListener('click', (e) => {
            e.preventDefault()
            console.log(e.target.name)
            if (e.target.name && e.target.name == "btn-confirmar-pago") {
                let cnf = window.confirm('Esta seguro que va registrar un pago')
                if (cnf) {
                   confirmarPago(e.target.dataset.id)
                }
            }
        }, false)
    } 
    
        
})

const getCliente = (CatastroBienesId) => {

    fetch(`/api/CatastroBienesApi/${CatastroBienesId}`)
    .then(response => {
        if (!response.ok) {
                alert("Error al obtener el cliente")
            }
        return response.json();
        })
    .then(datos => {
        console.log(datos, datos.clientesModel)
        document.querySelector('[name="cliente"]').value = datos.clientesModel.nombres       
    }).catch(error => {
            alert("Ocucion un error:", error)
        }
    )
}
const confirmarPago = (RecaudacionArId) => {
    
    fetch(`/api/RecaudacionAR/ConfirmarPago/${RecaudacionArId}`,
        {
            method: 'POST', // Specify the HTTP method as POST
            headers: {
                'Content-Type': 'application/json' // Indicate the data format being sent
                // Add any other necessary headers, like authorization tokens
            },
            body: JSON.stringify({id: RecaudacionArId }) // Convert your JavaScript object to a JSON string
        })
    .then(response => {
        if (!response.ok) {
            alert("Error al obtener el cliente")
        }
        return response.text();
    })
    .then(datos => {
        console.log(datos)
       
    }).catch(error => {
        alert("Ocucion un error:", error)
    }
    )
}
