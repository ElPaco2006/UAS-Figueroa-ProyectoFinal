import PySimpleGUI as sg
from form_manager import Form, change_form, form_loop
from api import APIRequest
import sys


class LoginForm(Form):
    def __init__(self):
        super().__init__('Login')

    def handle_event(self, event, values):
        match event:
            case 'Iniciar Sesión':
                self.__logIn(values['-USERNAME-'], values['-PASSWORD-'])
            case 'Registrarse':
                change_form(SignUpForm())
            case 'Salir':
                sys.exit()

    def __logIn(self, username, password):
        status_code, user = (
            APIRequest('login', 'GET')
            .add_param('username', username)
            .add_param('password', password)
            .call()
        )

        if status_code == 200:
            from Forms.main import MainForm
            change_form(MainForm(user['username']))

    def _build_layout(self):
        layout = [
            [sg.Text('Nombre de Usuario')],
            [sg.InputText(key='-USERNAME-')],
            [sg.Text('Contraseña')],
            [sg.InputText(key='-PASSWORD-', password_char='*')],
            [sg.Button('Iniciar Sesión', bind_return_key=True), sg.Button('Registrarse')],
            [sg.Button('Salir')]
        ]

        return layout

class SignUpForm(Form):
    def __init__(self):
        super().__init__('Registro')

    def handle_event(self, event, values):
        match event:
            case 'Registrarse':
                username = values['-USERNAME-']
                password = values['-PASSWORD-']
                confirm_password = values['-CONFIRM-PASSWORD-']
                email = values['-EMAIL-']
                first_name = values['-FIRSTNAME-']
                last_name = values['-LASTNAME-']

                if password != confirm_password:
                    sg.popup_error('Las contraseñas no coinciden')
                    return

                if not username:
                    sg.popup_error('No se especifico un nombre de usuario')
                    return
                if not password:
                    sg.popup_error('No se especifico una contraseña')
                    return
                if not email: email = None
                if not first_name: first_name = None
                if not last_name: last_name = None

                status_code, result = (
                    APIRequest('user', 'POST')
                    .add_param('username', username)
                    .add_param('password', password)
                    .add_param('firstname', first_name)
                    .add_param('lastname', last_name)
                    .add_param('email', email)
                    .call()
                )

                if status_code == 201:
                    sg.popup_ok('Usuario creado con exito.')
                    change_form(LoginForm())

            case 'Regresar':
                change_form(LoginForm())

    def _build_layout(self):
        FIELD_SIZE = 30
        FOO = 18
        layout = [
            [
                sg.Text('Nombre de Usuario*:', justification='right', size=FOO),
                sg.InputText('', key='-USERNAME-', size=FIELD_SIZE)
            ],
            [
                sg.Text('Contraseña*:', justification='right', size=FOO),
                sg.InputText(key='-PASSWORD-', size=FIELD_SIZE // 2, password_char='*'),
                sg.Text('Confirmar contraseña*:'),
                sg.InputText(key='-CONFIRM-PASSWORD-', size=FIELD_SIZE // 2, password_char='*')
            ],
            [
                sg.Text('Correo:', justification='right', size=FOO),
                sg.InputText('', key='-EMAIL-', size=FIELD_SIZE)
            ],
            [
                sg.Text('Nombre(s):', justification='right', size=FOO),
                sg.InputText('', key='-FIRSTNAME-', size=FIELD_SIZE)
            ],
            [
                sg.Text('Apellidos(s):', justification='right', size=FOO),
                sg.InputText('', key='-LASTNAME-', size=FIELD_SIZE)
            ],
            [sg.Button('Registrarse')],
            [sg.Button('Regresar')]
        ]

        return layout


if __name__ == '__main__':
    change_form(LoginForm())
    form_loop()
