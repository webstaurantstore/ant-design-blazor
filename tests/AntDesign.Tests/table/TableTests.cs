// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace AntDesign.Tests.Table
{
    public class TableTests : AntDesignTestBase
    {
        private sealed class Person
        {
            public int Id { get; set; }
            public string Name { get; set; } = default!;
            public string Surname { get; set; } = default!;
        }

        private IRenderedComponent<Table<Person>> CreatePersonsTable(
            IReadOnlyList<Person> persons,
            Action<ComponentParameterCollectionBuilder<Table<Person>>>? callback = null,
            bool enableSelection = false)
        {
            return Context.Render<Table<Person>>(x =>
            {
                x
                    .Add(b => b.DataSource, persons)
                    .Add(b => b.ChildContent, (Person p) =>
                    {
                        RenderFragment selection = b =>
                        {
                            b.OpenComponent<Selection>(0);
                            b.AddAttribute(1, nameof(Selection.Key), p.Id.ToString());
                            b.CloseComponent();
                        };

                        RenderFragment nameCol = b =>
                        {
                            b.OpenComponent<Column<string>>(0);
                            b.AddAttribute(1, nameof(Column<string>.Field), p.Name);
                            b.CloseComponent();
                        };

                        RenderFragment surnameCol = b =>
                        {
                            b.OpenComponent<Column<string>>(0);
                            b.AddAttribute(1, nameof(Column<string>.Field), p.Surname);
                            b.CloseComponent();
                        };

                        return builder =>
                        {
                            if (enableSelection) selection(builder);
                            nameCol(builder);
                            surnameCol(builder);
                        };
                    });

                callback?.Invoke(x);
            });
        }

        //[Fact]
        public void Renders_an_empty_table()
        {
            var persons = Array.Empty<Person>();

            var cut = CreatePersonsTable(persons);

            cut.RecordedMarkupMatches();
        }

        //[Fact]
        public void Renders_a_table_with_two_rows()
        {
            var persons = new[]
            {
                new Person {Id = 1, Name = "John", Surname = "Smith"},
                new Person {Id = 2, Name = "Jane", Surname = "Doe"}
            };

            var cut = CreatePersonsTable(persons);

            cut.RecordedMarkupMatches();
        }

        //[Fact]
        public void Can_render_after_changes_to_the_dataSource()
        {
            var persons = new List<Person>
            {
                new Person {Id = 1, Name = "John", Surname = "Smith"},
                new Person {Id = 2, Name = "Jane", Surname = "Doe"},
                new Person {Id = 3, Name = "Joe", Surname = "Doe"}
            };

            var cut = CreatePersonsTable(persons, b => b
                .Add(q => q.PageSize, 1)
                .Add(q => q.PageIndex, 3)
            );

            persons.RemoveAt(0);

            cut.Render(b => b.Add(q => q.DataSource, persons));

            cut.RecordedMarkupMatches();
        }

        //[Fact]
        public void Set_colspan_and_rowspan()
        {
            var persons = new[]
             {
                new Person {Id = 1, Name = "John", Surname = "Smith"},
                new Person {Id = 2, Name = "Jane", Surname = "Doe"}
            };

            var cut = Context.Render<Table<Person>>(x =>
            {
                x.Add(b => b.DataSource, persons)
                .Add(b => b.ChildContent, (Person p) =>
                {
                    RenderFragment selection = b =>
                    {
                        b.OpenComponent<Selection>(0);
                        b.AddAttribute(1, nameof(Selection.Key), p.Id.ToString());
                        b.AddAttribute(2, nameof(Selection.HeaderColSpan), 2);
                        b.AddAttribute(3, nameof(Selection.ColSpan), 1);
                        b.AddAttribute(4, nameof(Selection.RowSpan), 2);
                        b.CloseComponent();
                    };

                    RenderFragment nameCol = b =>
                    {
                        b.OpenComponent<Column<string>>(0);
                        b.AddAttribute(1, nameof(Column<string>.Field), p.Name);
                        b.AddAttribute(2, nameof(Column<string>.HeaderColSpan), 0);
                        b.AddAttribute(3, nameof(Column<string>.ColSpan), 2);
                        b.AddAttribute(4, nameof(Column<string>.RowSpan), 1);
                        b.CloseComponent();
                    };

                    RenderFragment surnameCol = b =>
                    {
                        b.OpenComponent<Column<string>>(0);
                        b.AddAttribute(1, nameof(Column<string>.Field), p.Surname);
                        b.AddAttribute(2, nameof(Column<string>.HeaderColSpan), 1);
                        b.AddAttribute(3, nameof(Column<string>.ColSpan), 0);
                        b.AddAttribute(4, nameof(Column<string>.RowSpan), 0);
                        b.CloseComponent();
                    };

                    return builder =>
                    {
                        nameCol(builder);
                        surnameCol(builder);
                    };
                });
            });

            cut.RecordedMarkupMatches();
        }
    }
}
