from http import HTTPStatus

import PySimpleGUI as sg
from form_manager import Form, change_form, form_loop
from api import APIRequest


class ProductsForm(Form):
    def __init__(self, username):
        self.username = username
        self.products = []
        self.__get_product_list()
        super().__init__('Productos')

    def handle_event(self, event, values):
        match event:
            case '-PRODUCTS-':
                products = values['-PRODUCTS-']
                if len(products) > 0:
                    product_name = products[0]
                    change_form(ProductForm(self.username, product_name))

            case 'Crear':
                change_form(ProductCreateForm(self.username))

            case 'Regresar':
                from Forms.main import MainForm
                change_form(MainForm(self.username))

    def _build_layout(self):
        layout = [
            [sg.Text(f'Productos de {self.username}')],
            [sg.Listbox(self.products, key='-PRODUCTS-', enable_events=True, select_mode='LISTBOX_SELECT_MODE_SINGLE',
                        size=(30, 15))],
            [sg.Button('Regresar'), sg.Button('Crear')],
        ]

        return layout

    def __get_product_list(self):
        status_code, data = APIRequest(f'{self.username}/products', 'GET').call()
        if status_code == 200:
            self.products = data['products']
        elif status_code == 204:
            self.products = []


class ProductForm(Form):
    def __init__(self, username, product_name):
        self.username = username
        self.product_name = product_name
        self.data = {}
        self.__get_product_info()
        super().__init__(product_name)

    def handle_event(self, event, values):
        match event:
            case 'Modificar':
                change_form(ProductEditForm(self.data))
            case 'Eliminar':
                status_code, _ = APIRequest(f'{self.username}/products/{self.product_name}', 'DELETE').call()
                if status_code == 204:
                    sg.popup_ok('Producto eliminado con exito.')
                    change_form(ProductsForm(self.username))
            case 'Regresar':
                change_form(ProductsForm(self.username))

    def _build_layout(self):
        FIELD_SIZE = 30
        layout = [
            [sg.Push(), sg.Text('Nombre del Producto:'), sg.Text(self.data.get('name', ' '), size=FIELD_SIZE)],
            [sg.Push(), sg.Text('Precio:'), sg.Text('$' + str(self.data.get('price', ' ')), size=FIELD_SIZE)],
            [sg.Push(), sg.Text('Usuario:'), sg.Text(self.data.get('owner', ' '), size=FIELD_SIZE)],
            [sg.Button('Modificar'), sg.Button('Eliminar')],
            [sg.Button('Regresar')]
        ]

        return layout

    def __get_product_info(self):
        status_code, data = APIRequest(f'{self.username}/products/{self.product_name}', 'GET').call()
        if status_code == 200:
            self.data = data


class ProductEditForm(Form):
    def __init__(self, data):
        self.data = data
        super().__init__(data.get('name'))

    def handle_event(self, event, values):
        match event:
            case 'Confirmar cambios':
                name = values['-NAME-']
                price = values['-PRICE-']

                if not name: name = '__keep__'
                if not price: price = '__keep__'

                status_code, result = (
                    APIRequest(f'{self.data.get('owner')}/products/{self.data.get('name')}', 'PATCH')
                    .add_param('name', name)
                    .add_param('price', price)
                    .call()
                )

                if status_code == 200:
                    sg.popup_ok('Producto modificado con exito.')
                    change_form(ProductForm(result['owner'], result['name']))

            case 'Regresar':
                change_form(ProductForm(self.data.get('owner'), self.data.get('name')))

    def _build_layout(self):
        FIELD_SIZE = 30
        FOO = 18
        layout = [
            [
                sg.Text('Nombre del Producto:', justification='right', size=FOO),
                sg.InputText(self.data.get('name', ''), key='-NAME-', size=FIELD_SIZE)
            ],
            [
                sg.Text('Precio: $', justification='right', size=FOO),
                sg.InputText(self.data.get('price', ''), key='-PRICE-', size=FIELD_SIZE)
            ],
            [sg.Button('Confirmar cambios')],
            [sg.Button('Regresar')]
        ]

        return layout


class ProductCreateForm(Form):
    def __init__(self, owner):
        self.owner = owner
        super().__init__('Crear Producto')

    def handle_event(self, event, values):
        match event:
            case 'Crear':
                name = values['-NAME-']
                price = values['-PRICE-']

                if not name:
                    sg.popup_error('Nombre no especificado')
                    return
                if not price:
                    sg.popup_error('Precio no especificado')
                    return

                status_code, result = (
                    APIRequest(f'{self.owner}/products/', 'POST')
                    .add_param('name', name)
                    .add_param('price', price)
                    .call()
                )

                if status_code == HTTPStatus.CREATED:
                    sg.popup_ok('Producto creado con exito.')
                    change_form(ProductForm(result['owner'], result['name']))

            case 'Regresar':
                change_form(ProductsForm(self.owner))

    def _build_layout(self):
        FIELD_SIZE = 30
        FOO = 18
        layout = [
            [
                sg.Text('Nombre del Producto*:', justification='right', size=FOO),
                sg.InputText('', key='-NAME-', size=FIELD_SIZE)
            ],
            [
                sg.Text('Precio*: $', justification='right', size=FOO),
                sg.InputText('', key='-PRICE-', size=FIELD_SIZE)
            ],
            [sg.Button('Crear')],
            [sg.Button('Regresar')]
        ]

        return layout


if __name__ == '__main__':
    change_form(ProductsForm('ElPaco2006'))
    form_loop()
