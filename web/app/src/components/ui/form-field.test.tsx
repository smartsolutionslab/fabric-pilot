import { zodResolver } from '@hookform/resolvers/zod';
import { cleanup, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { useForm } from 'react-hook-form';
import { afterEach, expect, test } from 'vitest';
import { z } from 'zod';
import { FormField } from './form-field';
import { NativeSelect } from './native-select';
import { Textarea } from './textarea';

// Without Vitest's globals, Testing Library does not unmount between tests by itself.
afterEach(cleanup);

test('a field with an error is invalid, announces the error and is described by it', () => {
  render(
    <FormField id="note" label="Note" error="Write a note.">
      {(control) => <Textarea {...control} />}
    </FormField>,
  );

  const note = screen.getByRole('textbox', { name: 'Note' });
  expect(note).toHaveAttribute('aria-invalid', 'true');
  expect(note).toHaveAccessibleDescription('Write a note.');
  expect(screen.getByRole('alert')).toHaveTextContent('Write a note.');
});

test('a field without an error is valid and described by its hint alone', () => {
  render(
    <FormField id="note" label="Note" description="At most 500 characters.">
      {(control) => <Textarea {...control} />}
    </FormField>,
  );

  const note = screen.getByRole('textbox', { name: 'Note' });
  expect(note).not.toHaveAttribute('aria-invalid');
  expect(note).toHaveAccessibleDescription('At most 500 characters.');
  expect(screen.queryByRole('alert')).not.toBeInTheDocument();
});

test('a native select is labelled by its field and chooses one of its options', async () => {
  render(
    <FormField id="team" label="Team">
      {(control) => (
        <NativeSelect {...control} defaultValue="blue">
          <option value="blue">Blue</option>
          <option value="green">Green</option>
        </NativeSelect>
      )}
    </FormField>,
  );

  const team = screen.getByRole('combobox', { name: 'Team' });
  await userEvent.selectOptions(team, 'Green');
  expect(team).toHaveValue('green');
});

const noteSchema = z.object({ note: z.string().trim().min(1, 'Write a note.') });

function NoteForm() {
  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm({ resolver: zodResolver(noteSchema), defaultValues: { note: '' } });

  return (
    <form noValidate onSubmit={handleSubmit(() => undefined)}>
      <FormField id="note" label="Note" error={errors.note?.message}>
        {(control) => <Textarea {...control} {...register('note')} />}
      </FormField>
      <button type="submit">Save</button>
    </form>
  );
}

test("with react-hook-form a registered field shows the schema's message and takes focus", async () => {
  render(<NoteForm />);

  await userEvent.click(screen.getByRole('button', { name: 'Save' }));

  expect(await screen.findByRole('alert')).toHaveTextContent('Write a note.');
  expect(screen.getByRole('textbox', { name: 'Note' })).toHaveFocus();
});
