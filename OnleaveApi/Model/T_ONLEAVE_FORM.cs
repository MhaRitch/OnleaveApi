using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace OnleaveApi.Model;

[Table("T_ONLEAVE_FORM")]
public partial class T_ONLEAVE_FORM
{
    [StringLength(6)]
    [Unicode(false)]
    public string? empno { get; set; }

    [StringLength(80)]
    [Unicode(false)]
    public string? empname { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? empdept { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? empsection { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? shft { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? leavetype { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dt_file { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dt_from { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dt_to { get; set; }

    public double? ttl_days { get; set; }

    public double? wo_pay { get; set; }

    public double? w_pay { get; set; }

    [Unicode(false)]
    public string? l_reason { get; set; }

    [Unicode(false)]
    public string? is_id { get; set; }

    public int? is_ctrFlag { get; set; }

    public int? is_mainFlag { get; set; }

    [StringLength(70)]
    [Unicode(false)]
    public string? dh_id { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? nrs_flag { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? hr_flag { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? is_flag { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? dh_flag { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? hrsm_flag { get; set; }

    public int? mainFlag { get; set; }

    public int? prdFlag { get; set; }

    public int? reject { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? infoStatus { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? remarks { get; set; }

    public int? adjustment { get; set; }

    public int? pay_flag { get; set; }

    [Key]
    public int ctrno { get; set; }

    public int? late_file { get; set; }
}
