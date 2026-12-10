import socket
from http import HTTPStatus

import PySimpleGUI as sg
from form_manager import Form, change_form, form_loop
from api import APIRequest
import os


class FilesForm(Form):
    def __init__(self, username):
        self.username = username
        self.files = []
        self.__get_files_list()
        super().__init__('Archivos')

    def handle_event(self, event, values):
        match event:
            case '-FILES-':
                files = values['-FILES-']
                if len(files) > 0:
                    file = files[0]
                    change_form(FileForm(self.username, file))

            case 'Subir':
                change_form(FileCreateForm(self.username))

            case 'Regresar':
                from Forms.main import MainForm
                change_form(MainForm(self.username))

    def _build_layout(self):
        layout = [
            [sg.Text(f'Archivos de {self.username}')],
            [sg.Listbox(self.files, key='-FILES-', enable_events=True, select_mode='LISTBOX_SELECT_MODE_SINGLE',
                        size=(30, 15))],
            [sg.Button('Regresar'), sg.Button('Subir')],
        ]

        return layout

    def __get_files_list(self):
        status_code, data = APIRequest(f'{self.username}/files', 'GET').call()
        if status_code == 200:
            self.files = data['files']
        elif status_code == 204:
            self.files = []


# Connecting with Server

class FileForm(Form):
    def __init__(self, username, filename):
        self.username = username
        self.filename = filename
        super().__init__(filename)

    def handle_event(self, event, values):
        match event:
            case 'Descargar':
                status_code, result = APIRequest(f'{self.username}/files/{self.filename}', 'GET').call()
                if status_code == HTTPStatus.OK:
                    filename = result['file']['filename']
                    host = result['endPoint']['host']
                    port = result['endPoint']['port']

                    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as s:
                        s.connect((host, port))

                        save_directory = sg.popup_get_folder('Ubicación de descarga:')
                        if save_directory is None: return
                        filepath = os.path.join(save_directory, filename)

                        sg.popup_non_blocking('Descargando...')
                        with open(filepath, 'wb') as file:
                            while True:
                                data = s.recv(4096)
                                if not data: break
                                file.write(data)
                        sg.popup_ok('Descarga finalizada.')

            case 'Modificar':
                change_form(FileEditForm(self.filename, self.username))
            case 'Eliminar':
                status_code, _ = APIRequest(f'{self.username}/files/{self.filename}', 'DELETE').call()
                if status_code == 204:
                    sg.popup_ok('Archivo eliminado con exito.')
                    change_form(FilesForm(self.username))
            case 'Regresar':
                change_form(FilesForm(self.username))

    def _build_layout(self):
        FIELD_SIZE = 30
        layout = [
            [sg.Push(), sg.Text('Nombre del Archivo:'), sg.Text(self.filename, size=FIELD_SIZE)],
            [sg.Push(), sg.Text('Usuario:'), sg.Text(self.username, size=FIELD_SIZE)],
            [sg.Button('Descargar'), sg.Button('Modificar'), sg.Button('Eliminar')],
            [sg.Button('Regresar')]
        ]

        return layout


class FileEditForm(Form):
    def __init__(self, filename, owner):
        self.filename = filename
        self.owner = owner
        super().__init__(filename)

    def handle_event(self, event, values):
        match event:
            case 'Confirmar cambios':
                _filename = values['-FILENAME-']

                if not _filename: _filename = '__keep__'

                status_code, result = (
                    APIRequest(f'{self.owner}/products/{self.filename}', 'PATCH')
                    .add_param('filename', _filename)
                    .call()
                )

                if status_code == 200:
                    sg.popup_ok('Archivo modificado con exito.')
                    change_form(FileForm(result['owner'], result['filename']))

            case 'Regresar':
                change_form(FileForm(self.owner, self.filename))

    def _build_layout(self):
        FIELD_SIZE = 30
        FOO = 18
        layout = [
            [
                sg.Text('Nombre del Archivo:', justification='right', size=FOO),
                sg.InputText(self.filename, key='-FILENAME-', size=FIELD_SIZE)
            ],
            [sg.Button('Confirmar cambios')],
            [sg.Button('Regresar')]
        ]

        return layout


class FileCreateForm(Form):
    def __init__(self, owner):
        self.owner = owner
        super().__init__('Subir Archivo')

    def handle_event(self, event, values):
        match event:
            case 'Subir':
                filename = values['-FILENAME-']
                file = values['Seleccionar archivo']

                if not file:
                    sg.popup_error('No se selecciono ningún archivo')
                    return

                if not filename:
                    filename = os.path.basename(file)

                status_code, result = (
                    APIRequest(f'{self.owner}/files', 'POST')
                    .add_param('filename', filename)
                    .call()
                )

                if status_code == HTTPStatus.ACCEPTED:
                    sg.popup_non_blocking('Enviando archivo...')
                    host = result['endPoint']['host']
                    port = result['endPoint']['port']
                    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as s:
                        s.connect((host, port))
                        with open(file, 'rb') as file:
                            s.sendfile(file)
                    sg.popup('Archivo enviado.')
                    change_form(FileForm(result['file']['owner'], result['file']['filename']))

            case 'Regresar':
                change_form(FilesForm(self.owner))

    def _build_layout(self):
        FIELD_SIZE = 30
        FOO = 18
        layout = [
            [
                sg.Text('Nombre del Archivo:', justification='right', size=FOO),
                sg.InputText('', key='-FILENAME-', size=FIELD_SIZE)
            ],
            [
                sg.Text(size=FIELD_SIZE, justification='right'),
                sg.FileBrowse('Seleccionar archivo')
            ],
            [sg.Button('Subir', bind_return_key=True)],
            [sg.Button('Regresar')]
        ]

        return layout


if __name__ == '__main__':
    change_form(FilesForm('ElPaco2006'))
    form_loop()
